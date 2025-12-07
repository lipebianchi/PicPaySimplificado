using Microsoft.AspNetCore.Mvc;
using PicPaySimplificado.DTOs;
using PicPaySimplificado.Infrastructure.Repository.Carteiras;
using PicPaySimplificado.Models;

namespace PicPaySimplificado.Controllers
{
    [ApiController]
    [Route("wallets")]
    public class WalletController : ControllerBase
    {
        private readonly IWalletRepository _repository;

        public WalletController(IWalletRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public async Task<IActionResult> CreateWallet([FromBody] CreateWalletDTO dto)
        {
            try
            {
                var wallet = new WalletEntity(dto.FullName, dto.Cpf, dto.Email, dto.Password, dto.Type);
                wallet.Deposit(dto.InitialBalance);

                await _repository.CreateAsync(wallet);
                await _repository.CommitAsync();

                return Created("", wallet);
            }
            catch(Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var wallets = await _repository.GetAllAsync();

                var response = wallets.Select(w => new WalletResponseDTO(
                    w.Id,
                    w.FullName,
                    w.Cpf.ToString(),
                    w.Email.ToString(),
                    w.Balance,
                    w.Type.ToString()
                ));

                return Ok(response);
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno", details = ex.Message });
            }
            
        }
    }
}
