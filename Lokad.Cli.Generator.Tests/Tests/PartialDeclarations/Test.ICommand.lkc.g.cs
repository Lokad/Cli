#nullable enable
namespace Test;
partial interface ICommand : global::Lokad.Cli.ICliParsed<global::Test.ICommand>
{
    // A separate holder allows parsing from the argument type's static initializers.
    private static class OptionNames__Cli
    {
        public static readonly global::System.Collections.Generic.IReadOnlyDictionary<char, global::Lokad.Cli.OptionValueMode> Short = new global::System.Collections.Generic.Dictionary<char, global::Lokad.Cli.OptionValueMode> {  };
        public static readonly global::System.Collections.Generic.IReadOnlyDictionary<string, global::Lokad.Cli.OptionValueMode> Long = new global::System.Collections.Generic.Dictionary<string, global::Lokad.Cli.OptionValueMode> {  };
    }

    static global::Test.ICommand global::Lokad.Cli.ICliParsed<global::Test.ICommand>.Parse(global::System.Collections.Generic.IReadOnlyList<string> arguments)
    {
        return ParseTokenizedCore__Cli(TokenizeCore__Cli(arguments));
    }

    static global::Lokad.Cli.TokenizedArguments global::Lokad.Cli.ICliParsed<global::Test.ICommand>.Tokenize(global::System.Collections.Generic.IReadOnlyList<string> arguments)
    {
        return TokenizeCore__Cli(arguments);
    }

    static bool global::Lokad.Cli.ICliParsed<global::Test.ICommand>.IsHelpRequested(global::Lokad.Cli.TokenizedArguments arguments)
    {
        if (arguments == null) throw new global::System.ArgumentNullException(nameof(arguments));

        return false;
    }

    static global::Test.ICommand global::Lokad.Cli.ICliParsed<global::Test.ICommand>.ParseTokenized(global::Lokad.Cli.TokenizedArguments arguments)
    {
        if (arguments == null) throw new global::System.ArgumentNullException(nameof(arguments));

        return ParseTokenizedCore__Cli(arguments);
    }

    static global::Lokad.Cli.CliHelp global::Lokad.Cli.ICliParsed<global::Test.ICommand>.Help()
    {
        return new global::Lokad.Cli.CliHelp(
            null,
            @"",
            global::System.Array.Empty<global::Lokad.Cli.CliHelpEntry>(),
            global::System.Array.Empty<global::Lokad.Cli.CliHelpEntry>(),
            new global::Lokad.Cli.CliHelp[]
            {
                HelpOf__Cli<global::Test.SecondChoice>(),
                HelpOf__Cli<global::Test.FirstChoice>(),
            });
    }

    private static global::Lokad.Cli.TokenizedArguments TokenizeCore__Cli(global::System.Collections.Generic.IReadOnlyList<string> arguments)
    {
        return global::Lokad.Cli.ArgumentTokenizer.Tokenize(
            arguments,
            OptionNames__Cli.Short,
            OptionNames__Cli.Long,
            false,
            global::Lokad.Cli.ShortOptionSyntax.GroupedValues,
            true);
    }

    private static global::Test.ICommand ParseTokenizedCore__Cli(global::Lokad.Cli.TokenizedArguments tokenized)
    {
        // Discrimination
        var choice = -1;
        string? choiceDiscriminator = null;
        if (tokenized.HasPositionalPrefix(@"second"))
        {
            if (choice >= 0)
                throw new global::Lokad.Cli.ParseException(@"incompatible options `" + choiceDiscriminator + @"` and `second`");
            choice = 0;
            choiceDiscriminator = @"second";
        }
        if (tokenized.HasPositionalPrefix(@"first"))
        {
            if (choice >= 0)
                throw new global::Lokad.Cli.ParseException(@"incompatible options `" + choiceDiscriminator + @"` and `first`");
            choice = 1;
            choiceDiscriminator = @"first";
        }

        if (choice < 0)
            throw new global::Lokad.Cli.ParseException(@"expected `second` or `first`");

        switch (choice)
        {
            case 0:
                return ParseChoice__Cli<global::Test.SecondChoice>(tokenized);
            case 1:
                return ParseChoice__Cli<global::Test.FirstChoice>(tokenized);
        }

        // Binding
        throw new global::System.InvalidOperationException();
    }

    private static global::Lokad.Cli.CliHelp HelpOf__Cli<TChoice>()
        where TChoice : global::Lokad.Cli.ICliParsed<TChoice>
    {
        return TChoice.Help();
    }

    private static TChoice ParseChoice__Cli<TChoice>(global::Lokad.Cli.TokenizedArguments arguments)
        where TChoice : global::Lokad.Cli.ICliParsed<TChoice>
    {
        return TChoice.ParseTokenized(arguments);
    }
}
