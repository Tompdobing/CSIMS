using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSIMS.BusinessLogic.DataLayer
{
   
        public class AddressDto
        {
            public string Street { get; set; }
            public string HouseNo { get; set; }
            public string County { get; set; }
            public string City { get; set; }
            public string PostCode { get; set; }
            public string AddressType { get; set; }
         }
}
