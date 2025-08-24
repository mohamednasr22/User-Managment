using System;

namespace User.Application.Dtos;

public class DepartmentDto
{
    public Guid Id { get; set; }
    public string LatinName { get; set; } = string.Empty;
    public string LocalName { get; set; } = string.Empty;
}

