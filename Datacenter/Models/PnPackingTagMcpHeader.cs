using System;
using System.Collections.Generic;

namespace Datacenter.Models;

public partial class PnPackingTagMcpHeader
{
    public long Id { get; set; }

    public string? ProductionOrderIdmcp { get; set; }

    public string? Line { get; set; }

    public string? ShopName { get; set; }

    public string? Seq { get; set; }

    public string? ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? ProductDetail { get; set; }

    public int LabelQty { get; set; }

    public int StdPack { get; set; }

    public string? ProductionOrderIdtlp { get; set; }

    public int Status { get; set; }

    public string? RunningNumberText { get; set; }

    public string UserInput { get; set; } = null!;

    public string? ErrorMessage { get; set; }

    public string CreateByUser { get; set; } = null!;

    public DateTime CreateByDate { get; set; }

    public string UpdateByUser { get; set; } = null!;

    public DateTime UpdateByDate { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public DateOnly? DeliveryDateTrue { get; set; }

    public int? DeliveryTimeId { get; set; }

    public string? DeliveryTimeText { get; set; }

    public string? CartonSize { get; set; }

    public string Po { get; set; } = null!;

    public string PoItem { get; set; } = null!;

    public string DoItem { get; set; } = null!;

    public virtual ICollection<PnPackingTagMcpDetail> PnPackingTagMcpDetails { get; set; } = new List<PnPackingTagMcpDetail>();
}
