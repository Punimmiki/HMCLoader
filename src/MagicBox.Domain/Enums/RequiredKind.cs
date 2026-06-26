namespace MagicBox.Domain.Enums;

/// <summary>
/// How a target field is marked in the IFI template header band (row 1).
/// Derived from the prefix on the field code cell:
///   "*"   => Required
///   "*/O" => EitherOr  (conditional: at least one of a group must be present,
///            e.g. "Require either period from or effective date from")
///   none  => Optional
/// </summary>
public enum RequiredKind
{
    Optional,
    Required,
    EitherOr
}
