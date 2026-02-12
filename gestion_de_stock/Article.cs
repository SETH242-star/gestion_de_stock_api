namespace gestion_de_stock
{
    public class Article
    {
        public int Id {  get; set; }
        private string _Reference;
        
        public string Reference{
            get { return _Reference; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("La référence de l'article ne peux pas etre vide");
                }
                _Reference = value;

            }
        }
        private int _Quantite;
        public int Quantite
        { 
            get {  return _Quantite; }
            set 
            {
                if(value < 0)
                {
                    throw new ArgumentException("La quantite ne peut pas etre negative");
                }
                _Quantite = value;
            }
        }
        private decimal _PrixUnitaire;
        public decimal PrixUnitaire
        { 
            get { return _PrixUnitaire; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Le prix unitaire ne doit pas etre negative");

                }
                _PrixUnitaire = value;
            }
        }
    }
}
