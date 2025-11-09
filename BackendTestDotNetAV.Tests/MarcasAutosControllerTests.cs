using BackendTestDotNetAV.Api.Controllers;
using BackendTestDotNetAV.Api.Data;
using BackendTestDotNetAV.Api.Models;
using BackendTestDotNetAV.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace BackendTestDotNetAV.Tests
{
    /// <summary>
    /// Pruebas unitarias para el controlador de marcas de autos.
    /// </summary>
    public class MarcasAutosControllerTests
    {
        private readonly AppDbContext _context;
        private readonly MarcasAutosController _controller;

        public MarcasAutosControllerTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            _context.MarcasAutos.RemoveRange(_context.MarcasAutos);
            _context.SaveChanges();

            _controller = new MarcasAutosController(_context);
        }

        [Fact(DisplayName = "GET /api/marcasautos → retorna lista vacía si no hay datos")]
        public async Task GetAll_ReturnsEmpty_WhenNoData()
        {
            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var marcas = Assert.IsAssignableFrom<IEnumerable<MarcaAutoDto>>(okResult.Value);

            Assert.Empty(marcas);
        }

        [Fact(DisplayName = "POST /api/marcasautos → agrega una marca correctamente")]
        public async Task Post_AddsMarca_ReturnsCreatedAtAction()
        {
            var nuevaMarca = new MarcaAuto { Nombre = "Chevrolet" };

            var result = await _controller.Post(nuevaMarca);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var marca = Assert.IsType<MarcaAuto>(created.Value);

            Assert.Equal("Chevrolet", marca.Nombre);
            Assert.Single(_context.MarcasAutos);
        }

        [Fact(DisplayName = "GET /api/marcasautos → retorna todas las marcas registradas")]
        public async Task GetAll_ReturnsAllMarcas()
        {
            _context.MarcasAutos.AddRange(
                new MarcaAuto { Nombre = "Toyota" },
                new MarcaAuto { Nombre = "Honda" },
                new MarcaAuto { Nombre = "Ford" }
            );
            _context.SaveChanges();

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var marcas = Assert.IsAssignableFrom<IEnumerable<MarcaAutoDto>>(okResult.Value);

            Assert.Equal(3, marcas.Count());
        }

        [Fact(DisplayName = "GET /api/marcasautos/{id} → retorna una marca existente")]
        public async Task GetById_ReturnsMarca_WhenExists()
        {
            var marca = new MarcaAuto { Nombre = "Mazda" };
            _context.MarcasAutos.Add(marca);
            _context.SaveChanges();

            var result = await _controller.GetById(marca.Id);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var dto = Assert.IsType<MarcaAutoDto>(okResult.Value);

            Assert.Equal("Mazda", dto.Nombre);
        }

        [Fact(DisplayName = "GET /api/marcasautos/{id} → retorna NotFound si no existe")]
        public async Task GetById_ReturnsNotFound_WhenDoesNotExist()
        {
            var result = await _controller.GetById(999);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact(DisplayName = "PUT /api/marcasautos/{id} → actualiza correctamente una marca existente")]
        public async Task Put_UpdatesExistingMarca_ReturnsNoContent()
        {
            var marca = new MarcaAuto { Nombre = "Kia" };
            _context.MarcasAutos.Add(marca);
            _context.SaveChanges();

            var updated = new MarcaAuto { Id = marca.Id, Nombre = "Kia Motors" };

            var result = await _controller.Put(marca.Id, updated);

            Assert.IsType<NoContentResult>(result);
            Assert.Equal("Kia Motors", _context.MarcasAutos.Find(marca.Id)!.Nombre);
        }

        [Fact(DisplayName = "DELETE /api/marcasautos/{id} → elimina una marca existente")]
        public async Task Delete_RemovesMarca_ReturnsNoContent()
        {
            var marca = new MarcaAuto { Nombre = "Subaru" };
            _context.MarcasAutos.Add(marca);
            _context.SaveChanges();

            var result = await _controller.Delete(marca.Id);

            Assert.IsType<NoContentResult>(result);
            Assert.Empty(_context.MarcasAutos);
        }
    }
}
