using DeptApi.Data;
using DeptApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace DeptApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManagerController : ControllerBase
    {
        private readonly DeptDbContext _context;
        public ManagerController(DeptDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Manager>>> GetManagers() =>
            await _context.Managers.ToListAsync();

        [HttpPost]
        public async Task<ActionResult<Manager>> PostManager(Manager manager)
        {
            _context.Managers.Add(manager);
            await _context.SaveChangesAsync();
            return manager;
        }
    }

}

