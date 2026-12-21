using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace CalendrierAvent.ViewModels.Pages
{
    public class GestionCasesViewModel:BaseViewModel
    {
        private readonly ICaseDataProvider _casedataprovider;
        public ObservableCollection<CaseViewModel> GestionCases { get; }

        public GestionCasesViewModel(ICaseDataProvider casedataprovider)
        {
            _casedataprovider = casedataprovider;
            GestionCases= new ObservableCollection<CaseViewModel>();
        }
        public void chargercases()
        {
            GestionCases.Clear();
            List<Case> cases = _casedataprovider.GetCases();
            foreach (Case cas in cases)
            {
                GestionCases.Add(new CaseViewModel(cas));
            }
        }

    }
}
