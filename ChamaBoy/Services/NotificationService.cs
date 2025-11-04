using ChamaBoy.Context;
using ChamaBoy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;

namespace ChamaBoy.Services
{
    public class NotificationService
    {
        private readonly ChamaBoyDbContext _context;
        private readonly UserManager<Usuario> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public NotificationService(ChamaBoyDbContext context, UserManager<Usuario> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<int> SaveFcmToken(string deviceToken)
        {
            try
            {
                var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
                var user = await _userManager.GetUserAsync(claimsPrincipal);

                if (user == null)
                    throw new ApplicationException("Usuário não está logado!");

                var usuario = _context.Users.FirstOrDefault(x => x.Id == user.Id);
                usuario.FcmToken = deviceToken;
                return _context.SaveChanges();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw new ApplicationException("Usuário não está logado!");

            }
        }
    }
}
