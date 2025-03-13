using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSIMS
{
    internal class localFormSetup
    {

        internal void SetFormIcon(KryptonForm form)
        {
            form.Icon = Properties.Resources.school;
        }

        public string AdmissionNoteDetails { get; set; }


    }
}
