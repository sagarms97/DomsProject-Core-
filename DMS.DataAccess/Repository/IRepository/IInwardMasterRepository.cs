using DMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DataAccess.Repository.IRepository
{
    public interface IInwardMasterRepository : IRepository<InwardMaster>
    {
        void update(InwardMaster obj);

        void UpdateForwardedStatus(InwardMaster obj, params string[] properties);
    }
}
