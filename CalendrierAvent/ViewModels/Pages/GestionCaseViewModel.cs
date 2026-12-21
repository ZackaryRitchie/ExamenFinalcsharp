using CalendrierAvent.Data.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalendrierAvent.ViewModels.Pages
{
    public class GestionCaseViewModel : BaseViewModel
    {
        private readonly ICaseDataProvider _caseDataProvider;

        

        public GestionCaseViewModel(ICaseDataProvider caseDataProvider)
        {
            _caseDataProvider = caseDataProvider;
        }


        public int NbCase=>_caseDataProvider.GetCases().Count;
        
    }
}
