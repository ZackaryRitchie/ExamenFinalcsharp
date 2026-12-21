namespace CalendrierAvent.Data.Models
{
    public class Participant
    {
        public int Id { get; set; }

        public string Prenom { get; set; } = string.Empty;

        public string Nom { get; set; } = string.Empty;

        // Relation 1:N avec Equipe : un participant fait partie d'au plus une équipe.
        //      Clé étrangère nullable : un participant peut être sans équipe.
        public int? EquipeId { get; set; }

        public Equipe? Equipe { get; set; }

        // TODO: Question 7 : relation N:M avec Case
        public ICollection<Ouverture> Ouverture { get; set; }
            = new List<Ouverture>();

        public Participant(string prenom, string nom,int equipeid, Equipe equipe)
        {
            Prenom=prenom;
            Nom=nom;
            EquipeId=equipeid;
            Equipe = equipe;
        }

        public Participant(string prenom, string nom) 
        {
            Prenom = prenom;
            Nom = nom;
        }
    }
}
