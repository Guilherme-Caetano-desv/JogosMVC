using Microsoft.AspNetCore.Mvc;
using JogosMVC.Context;
using Microsoft.EntityFrameworkCore;

namespace JogosMVC.Controllers
{
    public class ContaController : Controller
    {
        //Injetar o controle de banco de dados
        private readonly AppDbContext _context;

        public ContaController(AppDbContext context)
        {
            _context = context;
        }

        //Exibe o formulário de login do sistema
        [HttpGet]
        public IActionResult Login()
        {
            //Só mostraremos a tela de login se a pessoa não tiver SESSÃO
            if(HttpContext.Session.GetInt32("UsuarioId") != null)
            {
                return RedirectToAction("Index", "Jogos");
            }
            return View();
        }

        /* esta ação receba usuário e senha, valida no banco de dados
         * e se estiver tudo certo grava os dados da SESSION so usuário
         */
        [HttpPost]
        public async Task<IActionResult> Login (string email, string senha)
        {
            //Vamos verificar se email e senha foi preenchido
            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                ViewBag.Erro = "Preencha E-mail e Senha";
                return View();
            }

            //Encontrar email e senha no banco de dados
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email.Trim() == email.Trim() && u.Senha == senha);

            //Caso não exista o usuário ou senha no banco de dados
            if(usuario == null)
            {
                ViewBag.Erro = "E-mail ou Senha Inválido";
                return View();
            }

            /*Se localizou o usuário e senha
             * vai registrar a sessão do usuário
             */
            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("UsuarioEmail", usuario.Email);

            //Agora redirecionamos o usuário para a pagina de Index da HomeControler
            return RedirectToAction("Index", "Home");
        }

        //Encerra a Session do usuário (Sair / Logout)
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
