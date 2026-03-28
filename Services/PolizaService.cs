using Microsoft.EntityFrameworkCore;
using SegurosApi.Data;
using SegurosApi.DTOs;
using SegurosApi.Models;
using SegurosApi.Repositories;

namespace SegurosApi.Services
{
    public class PolizaService
    {
        private readonly PolizaRepository _polizaRepo;
        private readonly CoberturaRepository _coberturaRepo;

        public PolizaService(PolizaRepository polizaRepo, CoberturaRepository coberturaRepo)
        {
            _polizaRepo = polizaRepo;
            _coberturaRepo = coberturaRepo;
        }


        public Poliza EmitirPoliza(EmitirPolizaRequest request)
        {
            if (request.Vehiculo == null)
                throw new Exception("El vehículo no puede ser nulo.");

            //Validar si el vehículo ya tiene una póliza vigente
            bool yaExiste = _polizaRepo.VehiculoTienePolizaVigente(request.Vehiculo.Placa);
            
            if (yaExiste)
                throw new InvalidOperationException("El vehículo ya tiene una póliza vigente.");


            var cliente = _polizaRepo.ObtenerCliente(request.ClienteId);
            if (cliente == null)
                throw new Exception("Cliente no existe");
            
            var vehiculo = new Vehiculo
            {
                Placa = request.Vehiculo.Placa,
                Marca = request.Vehiculo.Marca,
                Modelo = request.Vehiculo.Modelo,
                Color = request.Vehiculo.Color,
                Anio = request.Vehiculo.Anio,
                ValorComercial = request.Vehiculo.ValorComercial
            };
            _polizaRepo.GuardarVehiculo(vehiculo);
           
            var coberturas = _coberturaRepo.Obtener(request.CoberturasIds);
            if (!coberturas.Any())
                throw new Exception("Debe seleccionar al menos una cobertura");
            
            var primaTotal = coberturas.Sum(c => c.MontoCobertura);

            var fechaEmision = DateTime.Now;
            var fechaInicio = fechaEmision;
            var fechaFin = fechaEmision.AddYears(1).AddDays(-1);

            //Generar número de póliza
            var lastNumero = _polizaRepo.ObtenerUltimoNumeroPoliza();

            int next = 1;
            if (!string.IsNullOrEmpty(lastNumero) && lastNumero.StartsWith("AU-"))
                next = int.Parse(lastNumero.Substring(3)) + 1;

            var numeroPoliza = $"AU-{next:D7}";

            var poliza = new Poliza
            {
                ClienteId = cliente.Id,
                VehiculoId = vehiculo.Id,
                FechaEmision = fechaEmision,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                SumaAsegurada = vehiculo.ValorComercial,
                PrimaTotal = primaTotal,
                NumeroPoliza = numeroPoliza
            };
            _polizaRepo.GuardarPoliza(poliza);
        
            var listaCoberturas = coberturas.Select(c => new PolizaCobertura
            {
                PolizaId = poliza.Id,
                CoberturaId = c.Id
            }).ToList();
            _polizaRepo.GuardarPolizaCoberturas(listaCoberturas);

            return poliza;
        }




        public PolizaDetalleResponse? ObtenerDetalle(int id)
        {
            var poliza = _polizaRepo.ObtenerDetalle(id);

            if (poliza == null)
                return null;

            return new PolizaDetalleResponse
            {
                NumeroPoliza = poliza.NumeroPoliza,
                NombreCliente = poliza.Cliente!.Nombre,
                Marca = poliza.Vehiculo != null ? poliza.Vehiculo.Marca : "",
                Modelo = poliza.Vehiculo != null ? poliza.Vehiculo.Modelo : "",
                Placa = poliza.Vehiculo != null ? poliza.Vehiculo.Placa : "",
                Color = poliza.Vehiculo != null ? poliza.Vehiculo.Color : "",
                FechaInicio = poliza.FechaInicio,
                FechaFin = poliza.FechaFin,
                PrimaTotal = poliza.PrimaTotal,
                Coberturas = poliza.PolizaCoberturas
                    .Select(pc => pc.Cobertura!.Nombre)
                    .ToList()
            };
        }

        public List<PolizaResumenResponse> ObtenerTodas()
        {
            return _polizaRepo.ObtenerTodas()
                .Select(p => new PolizaResumenResponse
                {
                    Id = p.Id,
                    NumeroPoliza = p.NumeroPoliza,
                    NombreCliente = p.Cliente != null ? p.Cliente.Nombre : "",
                    Marca = p.Vehiculo != null ? p.Vehiculo.Marca : "",
                    Placa = p.Vehiculo != null ? p.Vehiculo.Placa : "",
                    Modelo = p.Vehiculo != null ? p.Vehiculo.Modelo : "",
                    FechaEmision = p.FechaEmision,
                    PrimaTotal = p.PrimaTotal
                }).ToList();
        }
    }
}
