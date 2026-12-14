using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace JogosMVC.Filters
{
    public class SessaoObrigatoriaAttribute : ActionFilterAttribute
    {
        //Verifica se existe um usuário autenticado na Session
        //caso não tenha usuário autenticado, será direcionado para a tela de Login
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var usuarioId = context.HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                context.Result = new RedirectToActionResult("Login", "Conta", null);
            }
            base.OnActionExecuting(context);
        }
    }
}
