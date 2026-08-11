using Microsoft.EntityFrameworkCore;
using OnEstoque.Data;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnEstoque.Repositories
{
    public class UsuarioRepository : IUsuariosRepository
    {
        private readonly AppDbContext _ctx;
        public UsuarioRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Usuarios usuario)
        {
            usuario.CreatedAt = DateTime.Now;
            usuario.UpdatedAt = DateTime.Now;
            usuario.IsActive = true;
            await _ctx.Usuarios.AddAsync(usuario);
            await _ctx.SaveChangesAsync();
        }

        public async Task<List<Usuarios>?> GetAllUsuarios(int TenantId)
        {
            return await _ctx.Usuarios
                .AsNoTracking()
                .Where(u => u.TenantId == TenantId && !u.Deleted)
                .ToListAsync();
        }

        public async Task<Usuarios?> GetByIdAsync(int TenantId, int id)
        {
            return await _ctx.Usuarios.AsNoTracking().FirstOrDefaultAsync(f => f.TenantId == TenantId && f.Id == id && !f.Deleted);
        }

        public async Task<IEnumerable<Usuarios>> SearchByNameAsync(int empresaId, string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return Enumerable.Empty<Usuarios>();
            term = term.Trim();
            return await _ctx.Usuarios
                .AsNoTracking()
                .Where(u => u.TenantId == empresaId && !u.Deleted && EF.Functions.ILike(u.Nome, $"%{term}%"))
                .ToListAsync();
        }

        public async Task<Usuarios?> GetByLoginAsync(int empresaId, string login)
        {
            if (string.IsNullOrWhiteSpace(login)) return null;
            login = login.Trim();

            return await _ctx.Usuarios
                .FirstOrDefaultAsync(u => u.TenantId == empresaId && u.Login.ToLower() == login.ToLower() && !u.Deleted);
        }

        public async Task<Usuarios?> GetByNameAsync(int empresaId, string nome)
        {
            if (string.IsNullOrWhiteSpace(nome)) 
                return null;

            nome = nome.Trim();

            return await _ctx.Usuarios
                .FirstOrDefaultAsync(u => u.TenantId == empresaId && u.Nome.ToLower() == nome.ToLower() && !u.Deleted);
        }

        public async Task RemoveAsync(Usuarios? Usuario)
        {

            if(Usuario.Nome.Contains("*excluir*"))
            {
                Usuario.Deleted = true;
                Usuario.DeletedAt = DateTime.Now;
                Usuario.DeletedBy = Usuario.UpdatedBy;
            }

            _ctx.Usuarios.Update(Usuario);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Usuarios usuario)
        {
            usuario.UpdatedAt = DateTime.Now;
            _ctx.Usuarios.Update(usuario);
            await _ctx.SaveChangesAsync();
        }

        public async Task<bool> ExistsByLoginAsync(int TenantId, string login)
        {
            if (string.IsNullOrWhiteSpace(login)) return false;
            login = login.Trim();
            return await _ctx.Usuarios
                .AsNoTracking()
                .AnyAsync(u => u.TenantId == TenantId && u.Login.ToLower() == login.ToLower() && !u.Deleted);
        }

        public async Task<bool> ExistsByNameAsync(int TenantId, string nome)
        {
            if (string.IsNullOrWhiteSpace(nome)) return false;
            nome = nome.Trim();
            return await _ctx.Usuarios
                .AsNoTracking()
                .AnyAsync(u => u.TenantId == TenantId && u.Nome.ToLower() == nome.ToLower() && !u.Deleted);
        }
    }
}
