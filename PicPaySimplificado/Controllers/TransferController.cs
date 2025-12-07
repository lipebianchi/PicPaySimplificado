using Microsoft.AspNetCore.Mvc;
using PicPaySimplificado.DTOs;
using PicPaySimplificado.Service.UseCase;

namespace PicPaySimplificado.Controllers
{
    [ApiController]
    [Route("transfer")]
    public class TransferController : ControllerBase
    {
        private readonly TransferUseCase _transferUseCase;

        public TransferController(TransferUseCase transferUseCase)
        {
            _transferUseCase = transferUseCase;
        }

        [HttpPost]
        public async Task<IActionResult> Transfer([FromBody] TransferDTO request)
        {
            try
            {
                var transaction = await _transferUseCase.ExecuteAsync(request);

                return Ok(new {
                    message = "Transferência realizada com sucesso!",
                    data = new
                    {
                        payerId = transaction.PayerId,
                        payeeId = transaction.PayeeId,
                        value = transaction.Value,
                        creationDate = transaction.CreationDate
                    }
                });
            }catch(ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(new { message = ex.Message });
            }catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ocorreu um erro interno." });
            }
        }
    }
}
