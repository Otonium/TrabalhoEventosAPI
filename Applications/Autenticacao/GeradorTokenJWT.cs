using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EventosAPI.Domains;
using EventosAPI.Exceptions;

namespace EventosAPI.Applications.Autenticacao
{
    public class GeradorTokenJwt
    {
        private readonly IConfiguration _config;

        // Recebe as configurações do appsettings.json
        public GeradorTokenJwt(IConfiguration config)
        {
            _config = config;
        }

        public string GerarToken(Visitante visitante)
        {
            if (visitante is null)
                throw new DomainException("Visitante não pode ser nulo.");

            // Exemplo: UsuarioID pode ser int, Guid ou int? - trate conforme seu model
            string usuarioId = visitante.UsuarioID?.ToString()
                ?? throw new DomainException("UsuarioID inválido.");

            string nome = visitante.Nome ?? throw new DomainException("Nome do visitante ausente.");
            string email = visitante.Email ?? throw new DomainException("Email do visitante ausente.");

            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, usuarioId, ClaimValueTypes.Integer), // se for int
                    new Claim(ClaimTypes.Name, nome),
                    new Claim(ClaimTypes.Email, email)
                };

            // KEY -> chave secreta usada para assinar o token
            // garante que o token nao foi alterado
            var chave = _config["Jwt:Key"]!;

            // ISSUER -> quem gerou o token (nome da API / sistema que gerou)
            // a API valida se o token veio do emissor correto.
            var issuer = _config["Jwt:Issuer"]!;

            // AUDIENCE -> para quem o token foi criado
            // define qual sistema pode usar o token
            var audience = _config["Jwt:Audience"]!;

            // TEMPO DE EXPIRAÇÃO -> define quantos minutos o token será válido
            // depois disso, o usuário precisa logar novamente.
            var expiraEmMinutos = int.Parse(_config["Jwt:ExpiraEmMinutos"]!);

            // Converte a chave para bytes (necessário para criar a assinatura)
            var keyBytes = Encoding.UTF8.GetBytes(chave);

            // Segurança: exige uma chave com pelo menos 32 caracteres (256 bits)
            if (keyBytes.Length < 32)
            {
                throw new DomainException("Jwt: Key precisa ter pelo menos 32 caracteres (256 bits).");
            }

            // Cria a chave de segurança usada para assinar o token
            var securityKey = new SymmetricSecurityKey(keyBytes);

            // Define o algoritmo de assinatura do token
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Cria o token Jwt com todas as informações
            var token = new JwtSecurityToken(
                issuer: issuer,                                     // quem gerou token
                audience: audience,                                 // quem pode usar o token
                claims: claims,                                     // dados do usuário
                expires: DateTime.Now.AddMinutes(expiraEmMinutos), // validade do token
                signingCredentials: credentials                    // assinatura de segurança
            );

            // Converte o token para string e essa string é enviada para o cliente
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
