using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lokad.Cli;

/// <summary> Renders <see cref="CliHelp"/> metadata as help text. </summary>
internal static class HelpFormatter
{
    /// <summary> Maximum line width, in columns. </summary>
    private const int Width = 72;

    /// <summary> Indentation of the choice block. </summary>
    private const int ChoiceIndent = 4;

    /// <summary> Spaces between the longest choice label and its text. </summary>
    private const int ChoiceGap = 1;

    /// <summary> Indentation of option and argument labels. </summary>
    private const int EntryIndent = 4;

    /// <summary> Indentation of option and argument documentation. </summary>
    private const int EntryTextIndent = 8;

    /// <summary> Label of the choice without discriminator. </summary>
    private const string NoOption = "<no option>";

    /// <summary>
    ///     Documents <paramref name="root"/>: a choice group is shown in multi-mode, a concrete command in
    ///     single-mode. A non-empty <paramref name="path"/> first selects a nested node by discriminator.
    /// </summary>
    public static string Format(CliHelp root, string commandName, IReadOnlyList<string>? path)
    {
        if (commandName == null)
            throw new ArgumentNullException(nameof(commandName));

        var words = new List<string> { commandName };
        var node = root;

        if (path != null && path.Count > 0)
        {
            var resolved = Resolve(root, path, 0, words);
            if (resolved == null)
                throw new ArgumentException(
                    "No choice matches path: " + string.Join(" ", path), nameof(path));

            node = resolved;
        }
        else if (root.Choices.Count == 0 && root.Discriminator != null)
        {
            words.Add(root.Discriminator);
        }

        var sections = new List<string>();
        if (node.Choices.Count > 0)
            FormatMulti(node, sections);
        else
            FormatSingle(node, words, sections);

        return string.Join(Environment.NewLine + Environment.NewLine, sections);
    }

    /// <summary> Finds the node selected by a discriminator path, collecting command words on the way. </summary>
    internal static CliHelp? Resolve(CliHelp node, IReadOnlyList<string> path, int index, List<string> words)
    {
        if (index == path.Count) return node;

        foreach (var choice in node.Choices)
        {
            var next = index;
            var added = 0;

            if (choice.Discriminator != null)
            {
                if (choice.Discriminator != path[index]) continue;

                words.Add(choice.Discriminator);
                added = 1;
                next = index + 1;
            }

            var resolved = Resolve(choice, path, next, words);
            if (resolved != null) return resolved;

            words.RemoveRange(words.Count - added, added);
        }

        return null;
    }

    /// <summary> Formats a choice group: description, choice block, common options. </summary>
    internal static void FormatMulti(CliHelp node, List<string> sections)
    {
        if (node.Documentation.Length > 0)
            sections.Add(string.Join(Environment.NewLine, Wrap(node.Documentation, 0, 0)));

        var leaves = new List<(string Label, CliHelp Node)>();
        CollectLeaves(node, string.Empty, leaves);

        // A choice without discriminator comes first.
        var ordered = leaves.Where(l => l.Label.Length == 0)
            .Concat(leaves.Where(l => l.Label.Length > 0))
            .Select(l => (Label: l.Label.Length == 0 ? NoOption : l.Label, l.Node))
            .ToList();

        var labelWidth = ordered.Max(l => l.Label.Length);
        var textColumn = ChoiceIndent + labelWidth + ChoiceGap;
        var block = new StringBuilder("Choices:");
        var first = true;
        foreach (var (label, leaf) in ordered)
        {
            block.Append(Environment.NewLine);
            if (!first)
                block.Append(Environment.NewLine);

            first = false;
            var lines = Wrap(leaf.Documentation, textColumn, textColumn);
            block.Append(new string(' ', ChoiceIndent)).Append(label);
            block.Append(new string(' ', labelWidth - label.Length + ChoiceGap));
            block.Append(string.Join(Environment.NewLine, lines).TrimStart());
        }

        sections.Add(block.ToString());

        var common = leaves[0].Node.Options
            .Where(o => leaves.All(l => l.Node.Options.Any(x => x.Key == o.Key)))
            .ToList();
        AddEntries(sections, "Options:", common);
    }

    /// <summary> Flattens nested choices into labelled concrete choices. </summary>
    internal static void CollectLeaves(CliHelp node, string prefix, List<(string, CliHelp)> leaves)
    {
        foreach (var choice in node.Choices)
        {
            var label = choice.Discriminator == null
                ? prefix
                : prefix.Length == 0 ? choice.Discriminator : prefix + " " + choice.Discriminator;

            if (choice.Choices.Count == 0)
                leaves.Add((label, choice));
            else
                CollectLeaves(choice, label, leaves);
        }
    }

    /// <summary> Formats a concrete command: usage, description, arguments, options. </summary>
    internal static void FormatSingle(CliHelp node, List<string> words, List<string> sections)
    {
        var usage = new StringBuilder("Usage: ").Append(string.Join(" ", words));
        if (node.Options.Count > 0)
            usage.Append(" [options]");

        foreach (var positional in node.Positionals)
            usage.Append(' ').Append(positional.Label);

        sections.Add(usage.ToString());

        if (node.Documentation.Length > 0)
            sections.Add(string.Join(Environment.NewLine, Wrap(node.Documentation, ChoiceIndent, ChoiceIndent)));

        AddEntries(sections, "Arguments:", node.Positionals);
        AddEntries(sections, "Options:", node.Options);
    }

    /// <summary> Adds a block of labelled entries under a heading, if there are entries. </summary>
    internal static void AddEntries(List<string> sections, string heading, IReadOnlyList<CliHelpEntry> entries)
    {
        if (entries.Count == 0) return;

        var block = new StringBuilder(heading);
        var first = true;
        foreach (var entry in entries)
        {
            block.Append(Environment.NewLine);
            if (!first)
                block.Append(Environment.NewLine);

            first = false;
            block.Append(new string(' ', EntryIndent)).Append(entry.Label);
            foreach (var line in Wrap(entry.Documentation, EntryTextIndent, EntryTextIndent))
                block.Append(Environment.NewLine).Append(line);
        }

        sections.Add(block.ToString());
    }

    /// <summary>
    ///     Word-wraps <paramref name="text"/> so lines are at most <see cref="Width"/> columns, counting the
    ///     indent. The first line starts at column <paramref name="firstColumn"/> (the caller writes the
    ///     leading text of that line when it is not zero-based), following lines at <paramref name="indent"/>.
    /// </summary>
    private static List<string> Wrap(string text, int firstColumn, int indent)
    {
        var lines = new List<string>();
        var current = new StringBuilder();
        var column = firstColumn;
        var lineStart = firstColumn;
        var empty = true;

        foreach (var word in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!empty && column + 1 + word.Length > Width)
            {
                lines.Add(new string(' ', lineStart) + current);
                current.Clear();
                column = indent;
                lineStart = indent;
                empty = true;
            }

            if (!empty)
            {
                current.Append(' ');
                column++;
            }

            current.Append(word);
            column += word.Length;
            empty = false;
        }

        lines.Add(new string(' ', lineStart) + current);
        return lines;
    }
}
