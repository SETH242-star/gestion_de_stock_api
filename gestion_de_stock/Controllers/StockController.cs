using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using gestion_de_stock;

namespace gestion_de_stock.Controllers
{
    [ApiController]
    [Route("api/stock")]
    public class StockController : ControllerBase
    {
        //Liste d'articles
        private static List<Article> articles = new List<Article>
        {
            new Article {Id = 1, Reference = "The Last of Us Part 1", Quantite = 20, PrixUnitaire = 53000},
            new Article {Id = 2, Reference = "SpiderMan 2", Quantite = 50, PrixUnitaire = 53000},
            new Article {Id = 3, Reference = "Elden Ring", Quantite = 40, PrixUnitaire = 26500}
        };


        [HttpGet]
        public ActionResult<List<Article>> GetAll() // permet d'obtenir tous les articles de ma liste
        {
            return Ok(articles);// renvoie un code 200
        }

        [HttpGet("{id}")]
        public ActionResult<Article> GetById(int id)// permet de chercher un article grâce à son Id
        {
            var article = articles.FirstOrDefault(a => a.Id == id);//déclaration une variable article

            if (article == null)
            { return NotFound(); } // Renvoie un code 404 si la condition est respecté

            return Ok(article);// renvoie un code 200
        }

        [HttpPost]
        public ActionResult Add(Article article)// permet d'ajouter un nouvelle article à la liste
        {
            articles.Add(article); // ajoute un article à la liste 

            return Ok(article);
        }

        [HttpPut("{id}/vendre")]
        public ActionResult Vendre(int id)
        {
            var article = articles.FirstOrDefault(a => a.Id == id); // permet de modifier la quantité d'un article

            if (article == null)
            { return NotFound("Article non trouvé"); } // affiche un code 404 si aucun article n'est trouvé

            if (article.Quantite <= 0)
            { return BadRequest("La quantite est insuffisante"); } // affiche un méssage si la quantité est <= à 0

            article.Quantite -= 1;// Fait -1 une fois la vente effectuer
            return Ok(article); // code 200

        }

    }
}
