using System;
using System.ComponentModel;
using uapabackend.Datos;
using uapabackend.Entidades;
using OfficeOpenXml;
using Microsoft.EntityFrameworkCore;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace uapabackend.Repositorios
{
    public class LugarRepository : ILugarRepository
    {
        private readonly ApplicationDbContext _context;

        public LugarRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<List<Tlugar>> ObtenerDepartamentosAsync()
        {
            return await _context.PFT_TLUGAR
                .Where(x => x.LUGA_CODIGO_LISTA == 1)
                .ToListAsync();
        }

        public async Task<List<Tlugar>> ObtenerMunicipiosPorDepartamentoAsync(string departamentoId)
        {
            return await _context.PFT_TLUGAR
               .Where(x => x.LUGA_CODIGO_LISTA == 2 && x.LUGA_DEPENDE == departamentoId)
               .ToListAsync();
        }

        public async Task<string> CargarDesdeExcelAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Debe subir un archivo Excel válido.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;

            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets[0];
            if (worksheet == null)
                throw new ArgumentException("El archivo no contiene hojas.");

            int rowCount = worksheet.Dimension.Rows;

            for (int row = 12; row <= rowCount; row++) 
            {
                string codigoDepartamento = worksheet.Cells[row, 1].Text.Trim();
                string nombreDepartamento = worksheet.Cells[row, 2].Text.Trim();
                string codigoMunicipio = worksheet.Cells[row, 3].Text.Trim();
                string nombreMunicipio = worksheet.Cells[row, 4].Text.Trim();


                if (!string.IsNullOrWhiteSpace(codigoDepartamento) && codigoDepartamento.Length <= 2)
                {
                    if (!await _context.PFT_TLUGAR
                        .AnyAsync(l => l.LUGA_CODIGO == codigoDepartamento))
                    {
                        var depto = new Tlugar
                        {
                            LUGA_CODIGO = codigoDepartamento,
                            LUGA_CODIGO_LISTA = 1,
                            LUGA_CODIGO_LUGAR = codigoDepartamento,
                            LUGA_DESCRIPCION = nombreDepartamento,
                            LUGA_TIPO_LUGAR = 1,
                            LUGA_DEPENDE = null,
                            LUGA_ESTADO = true
                        };
                        _context.PFT_TLUGAR.Add(depto);
                        await _context.SaveChangesAsync();
                    }
                }

                if (!string.IsNullOrWhiteSpace(codigoMunicipio) && codigoMunicipio.Length <= 5)
                {
                    if (!await _context.PFT_TLUGAR
                         .AnyAsync(l => l.LUGA_CODIGO == codigoMunicipio))
                    {
                        var municipio = new Tlugar
                        {
                            LUGA_CODIGO = codigoMunicipio,
                            LUGA_CODIGO_LISTA = 2,
                            LUGA_CODIGO_LUGAR = codigoMunicipio,
                            LUGA_DESCRIPCION = nombreMunicipio,
                            LUGA_TIPO_LUGAR = 2,
                            LUGA_DEPENDE = codigoDepartamento,
                            LUGA_ESTADO = true
                        };
                        _context.PFT_TLUGAR.Add(municipio);
                        await _context.SaveChangesAsync();
                    }
                }
            }

           
            return "Datos cargados correctamente.";
        }

       
    }
}
