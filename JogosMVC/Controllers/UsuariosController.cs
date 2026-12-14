using JogosMVC.Models;
using Microsoft.AspNetCore.Mvc;
using JogosMVC.Context;
using JogosMVC.Filters;

namespace JogosMVC.Controllers
{
    [SessaoObrigatoria]
    public class UsuariosController : Controller
    {
        //Injetar o banco de dados 
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        //carregar os usuarios cadastrados
        public IActionResult Index()
        {
            var usuarios = _context.Usuarios.OrderBy(u => u.Email);
            return View(usuarios);
        }

        //Exibir formulário de cadastro de novos usuários
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //Verificar se e-mail é unico cadastro novo usuário no usuário no banco
        [HttpPost]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            //retirando espaços de Email
            usuario.Email = usuario.Email.Trim();

            //verificar se e-mail já existe
            if (_context.Usuarios.Any(u => u.Email == usuario.Email))
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
                return View(usuario);
            }

            if (ModelState.IsValid)
            {
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(usuario);
        }
        
        //Exibir formulário de edição
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return View(usuario);
        }

        //Salvar edição do usuário no banco
        [HttpPost]
        public async Task<IActionResult> Edit(Usuario usuario)
        {
            usuario.Email = usuario.Email.Trim();

            //verificar se e-mail já pertence a outro usuário
            if (_context.Usuarios.Any(u => u.Email == usuario.Email && u.Id != usuario.Id))
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
                return View(usuario);
            }

            if (ModelState.IsValid)
            {
                _context.Usuarios.Update(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(usuario);
        }

        //Exibir confirmação de exclusão
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return View(usuario);
        }

        //Excluir usuário do banco
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}