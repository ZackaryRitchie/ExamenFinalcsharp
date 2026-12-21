using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using CalendrierAvent.Data.Models.EnumPersonnalises;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendrierAvent.ViewModels.Pages
{
    public class FormulaireCaseViewModel : BaseViewModel
    {
        private readonly ICaseDataProvider _caseDataProvider;

        /// <summary>
        /// Valeurs de l'enum TypeSurprise, affichées dans le ComboBox du formulaire
        /// </summary>
        public List<TypeSurprise> Types { get; } =
            Enum.GetValues(typeof(TypeSurprise)).Cast<TypeSurprise>().ToList();

        /// <summary>
        /// La case du formulaire d'ajout
        /// </summary>
        public CaseViewModel _NouvelleCase;

        public CaseViewModel NouvelleCase
        {
            get { return _NouvelleCase; }
            set
            {
                if (_NouvelleCase != value)
                {
                    _NouvelleCase = value;
                    RaisePropertyChanged();
                }
            }
        }

        /// <summary>
        /// Crée le ViewModel du formulaire avec une nouvelle case vide
        /// </summary>
        /// <param name="caseDataProvider">Le fournisseur de données des cases</param>
        public FormulaireCaseViewModel(ICaseDataProvider caseDataProvider)
        {
            _caseDataProvider = caseDataProvider;
            NouvelleCase = new CaseViewModel(new Case());
        }

        /// <summary>
        /// Ajoute la nouvelle case dans la base de données, seulement si elle est valide
        /// et si son jour n'a pas déjà une case
        /// </summary>
        /// <returns>Vrai si la case a été ajoutée, faux si elle n'est pas valide ou si l'ajout est refusé</returns>
        public bool Enregistrer()
        {
            if (!NouvelleCase.EstValide)
            {
                return false;
            }

            Case cases = new Case { Jour=NouvelleCase.Jour, Description=NouvelleCase.Description, Titre=NouvelleCase.Titre, Points=NouvelleCase.Points, Type=NouvelleCase.Type };
            _caseDataProvider.AjouterCase(cases);

            return true;
        }
    }
}
