using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnPackingTagMcpDetail
{
    public long Id { get; set; }

    public long PnPackingTagMcpHeadersId { get; set; }

    public string GenerateDate { get; set; } = null!;

    public int LabelSubIndex { get; set; }

    public int Qty { get; set; }

    public int Status { get; set; }

    public string CreateByUser { get; set; } = null!;

    public DateTime CreateByDate { get; set; }

    public string UpdateByUser { get; set; } = null!;

    public DateTime UpdateByDate { get; set; }

    public bool CheckDelivery { get; set; }

    public virtual PnPackingTagMcpHeader PnPackingTagMcpHeaders { get; set; } = null!;
}
