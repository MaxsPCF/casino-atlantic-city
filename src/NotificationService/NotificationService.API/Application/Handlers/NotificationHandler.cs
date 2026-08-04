using NotificationService.API.Domain;
using NotificationService.API.Domain.Interfaces;

namespace NotificationService.API.Application.Handlers
{
    public class NotificationHandler
    {
        private readonly INotificationRepository _repo;
        private readonly IMailService _mail;
        private readonly ILogger<NotificationHandler> _logger;

        public NotificationHandler(INotificationRepository repo, IMailService mail,
            ILogger<NotificationHandler> logger)
        {
            _repo = repo; 
            _mail = mail; 
            _logger = logger;
        }

        public async Task HandleAsync(NotificacionMensaje msg)
        {
            _logger.LogInformation("Eviando notificacion para IdCarga={Id} a {User}", msg.IdCarga, msg.Usuario);

            var html = $@"
                            <html><body style='font-family:Arial,sans-serif;max-width:600px;margin:auto'>
                              <div style='background:#1a1a2e;padding:20px;text-align:center'>
                                <h1 style='color:#f0c040'>Casino Atlantic City</h1>
                              </div>
                              <div style='padding:30px;background:#f9f9f9'>
                                <h2>Carga masiva finalizada</h2>
                                <table style='width:100%;border-collapse:collapse'>
                                  <tr><td style='padding:8px;border-bottom:1px solid #ddd'>ID de Carga</td>
                                      <td style='padding:8px;border-bottom:1px solid #ddd;text-align:right'>#{msg.IdCarga}</td></tr>
                                  <tr><td style='padding:8px;border-bottom:1px solid #ddd'>Total registros</td>
                                      <td style='padding:8px;border-bottom:1px solid #ddd;text-align:right'>{msg.TotalRegistros}</td></tr>
                                  <tr style='color:green'><td style='padding:8px;border-bottom:1px solid #ddd'>OK</td>
                                      <td style='padding:8px;border-bottom:1px solid #ddd;text-align:right'>{msg.RegistrosOk}</td></tr>
                                  <tr style='color:red'><td style='padding:8px;border-bottom:1px solid #ddd'>Fallidos</td>
                                      <td style='padding:8px;border-bottom:1px solid #ddd;text-align:right'>{msg.RegistrosFallidos}</td></tr>
                                  <tr><td style='padding:8px'>Fecha fin</td>
                                      <td style='padding:8px;text-align:right'>{msg.FechaFin:dd/MM/yyyy HH:mm:ss} UTC</td></tr>
                                </table>
                              </div>
                            </body></html>";

            await _mail.SendAsync(msg.Usuario, $"Carga #{msg.IdCarga} finalizada — Casino Atlantic City", html);
            await _repo.UpdateEstadoNotificadoAsync(msg.IdCarga);
            _logger.LogInformation("Notificacion completada para IdCarga={Id}", msg.IdCarga);
        }
    }
}
