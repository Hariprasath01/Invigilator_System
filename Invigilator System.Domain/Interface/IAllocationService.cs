using Invigilator_System.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invigilator_System.Domain.Interface
{
    public interface IAllocationService
    {
        //Task GenerateDraftAsync(DateTime weekStart);
        Task ApproveAllocationAsync(int allocationId);
        Task PublishAllocationAsync(int allocationId);
        Task<List<Allocation>> GetAllocationsForInvigilatorAsync(int invigilatorId);
    }
}
