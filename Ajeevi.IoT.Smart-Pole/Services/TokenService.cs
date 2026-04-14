using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.Models;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class TokenService
    {
        private readonly ApplicationDBContext _context;

        public TokenService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task RevokeToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var expiry = jwtToken.ValidTo;

            var revoked = new RevokedToken
            {
                Id = Tools.GenerateId(),
                Token = token,
                Expiry = expiry
            };

            await _context.RevokedTokens.AddAsync(revoked);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsTokenRevoked(string token)
        {
            return await _context.RevokedTokens.AnyAsync(x => x.Token == token);
        }
    }
}