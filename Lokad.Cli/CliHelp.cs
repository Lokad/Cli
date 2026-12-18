using System;
using System.Collections.Generic;

namespace Lokad.Cli;

/// <summary>
///     One documented entry (positional argument or named option) of a <see cref="CliHelp"/> node.
/// </summary>
public sealed class CliHelpEntry
{
    /// <summary> Creates an entry. </summary>
    /// <param name="key"> Identity used to match equivalent options across choices. </param>
    /// <param name="label"> Label shown in the help, e.g. <c>-t, --third &lt;arg&gt;</c>. </param>
    /// <param name="documentation"> User-facing documentation. </param>
    public CliHelpEntry(string key, string label, string documentation)
    {
        Key = key ?? throw new ArgumentNullException(nameof(key));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        Documentation = documentation ?? throw new ArgumentNullException(nameof(documentation));
    }

    /// <summary> Identity used to match equivalent options across choices. </summary>
    public string Key { get; }

    /// <summary> Label shown in the help. </summary>
    public string Label { get; }

    /// <summary> User-facing documentation. </summary>
    public string Documentation { get; }
}

/// <summary>
///     Help metadata of a generated argument type: a concrete command, or a choice group of nested nodes.
/// </summary>
public sealed class CliHelp
{
    /// <summary> Creates a help node. </summary>
    /// <param name="discriminator"> Word(s) selecting this node among its siblings, or null. </param>
    /// <param name="documentation"> User-facing description. </param>
    /// <param name="positionals"> Positional arguments. </param>
    /// <param name="options"> Named options, including the discriminator option if any. </param>
    /// <param name="choices"> Nested choices; empty for a concrete command. </param>
    public CliHelp(
        string? discriminator,
        string documentation,
        IReadOnlyList<CliHelpEntry> positionals,
        IReadOnlyList<CliHelpEntry> options,
        IReadOnlyList<CliHelp> choices)
    {
        Discriminator = discriminator;
        Documentation = documentation ?? throw new ArgumentNullException(nameof(documentation));
        Positionals = positionals ?? throw new ArgumentNullException(nameof(positionals));
        Options = options ?? throw new ArgumentNullException(nameof(options));
        Choices = choices ?? throw new ArgumentNullException(nameof(choices));
    }

    /// <summary> Word selecting this node among its siblings, or null. </summary>
    public string? Discriminator { get; }

    /// <summary> User-facing description. </summary>
    public string Documentation { get; }

    /// <summary> Positional arguments. </summary>
    public IReadOnlyList<CliHelpEntry> Positionals { get; }

    /// <summary> Named options. </summary>
    public IReadOnlyList<CliHelpEntry> Options { get; }

    /// <summary> Nested choices; empty for a concrete command. </summary>
    public IReadOnlyList<CliHelp> Choices { get; }
}
