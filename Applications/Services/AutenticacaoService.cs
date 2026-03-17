using EventosAPI.Applications.Autenticacao;
using EventosAPI.Domains;
using EventosAPI.DTOs.AutenticacaoDto;
using EventosAPI.Exceptions;
using EventosAPI.Interfaces;

namespace EventosAPI.Applications.Services
{
    public class AutenticacaoService
    {
        private readonly IVisitanteRepository _repository;
        private readonly GeradorTokenJwt _tokenJwt;

        public AutenticacaoService(IVisitanteRepository repository, GeradorTokenJwt tokenJwt)
        {
            _repository = repository;
            _tokenJwt = tokenJwt;
        }

        // compara a hash SHA256 
        private static bool VerificarSenha(string senhaDigitada, byte[] senhaHashBanco)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var hashDigitado = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(senhaDigitada));

            return hashDigitado.SequenceEqual(senhaHashBanco);
        }

        public TokenDto Login(LoginDto loginDto)
        {
            Visitante visitante = _repository.ObterPorEmail(loginDto.Email);

            if (visitante == null)
            {
                throw new DomainException("E-mail ou senha inválidos");
            }

            // comparar a senha digitada com a senha armazenada
            if (!VerificarSenha(loginDto.Senha, visitante.Senha))
            {
                throw new DomainException("E-mail ou senha inválidos");
            }

            // gerando o token
            var token = _tokenJwt.GerarToken(visitante);

            TokenDto novoToken = new TokenDto { Token = token };

            return novoToken;
        }
    }
}