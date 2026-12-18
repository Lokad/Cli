#nullable enable
namespace Test;
partial record TokenizationOptions : global::Lokad.Cli.ICliParsed<global::Test.TokenizationOptions>
{
    // A separate holder allows parsing from the argument type's static initializers.
    private static class OptionNames__Cli
    {
        public static readonly global::System.Collections.Generic.IReadOnlyDictionary<char, global::Lokad.Cli.OptionValueMode> Short = new global::System.Collections.Generic.Dictionary<char, global::Lokad.Cli.OptionValueMode> { ['c'] = global::Lokad.Cli.OptionValueMode.Required, ['p'] = global::Lokad.Cli.OptionValueMode.Required, ['v'] = global::Lokad.Cli.OptionValueMode.None, ['V'] = global::Lokad.Cli.OptionValueMode.None, ['f'] = global::Lokad.Cli.OptionValueMode.Verbatim, ['o'] = global::Lokad.Cli.OptionValueMode.OptionalAttached, ['e'] = global::Lokad.Cli.OptionValueMode.Required, ['h'] = global::Lokad.Cli.OptionValueMode.None, ['m'] = global::Lokad.Cli.OptionValueMode.None };
        public static readonly global::System.Collections.Generic.IReadOnlyDictionary<string, global::Lokad.Cli.OptionValueMode> Long = new global::System.Collections.Generic.Dictionary<string, global::Lokad.Cli.OptionValueMode> { [@"from-ctor"] = global::Lokad.Cli.OptionValueMode.Required, [@"raw-param"] = global::Lokad.Cli.OptionValueMode.Required, [@"verbose"] = global::Lokad.Cli.OptionValueMode.None, [@"chatty"] = global::Lokad.Cli.OptionValueMode.None, [@"field"] = global::Lokad.Cli.OptionValueMode.Verbatim, [@"optional"] = global::Lokad.Cli.OptionValueMode.Required, [@"format"] = global::Lokad.Cli.OptionValueMode.OptionalAttached, [@"flag-value"] = global::Lokad.Cli.OptionValueMode.OptionalAttached, [@"code"] = global::Lokad.Cli.OptionValueMode.Required, [@"help"] = global::Lokad.Cli.OptionValueMode.None, [@"mode"] = global::Lokad.Cli.OptionValueMode.None };
        public static readonly global::System.Collections.Generic.IReadOnlyDictionary<char, global::Lokad.Cli.OptionValueMode> HelpShort = new global::System.Collections.Generic.Dictionary<char, global::Lokad.Cli.OptionValueMode> { ['h'] = global::Lokad.Cli.OptionValueMode.None };
        public static readonly global::System.Collections.Generic.IReadOnlyDictionary<string, global::Lokad.Cli.OptionValueMode> HelpLong = new global::System.Collections.Generic.Dictionary<string, global::Lokad.Cli.OptionValueMode> { [@"help"] = global::Lokad.Cli.OptionValueMode.None };
        public static readonly global::Lokad.Cli.CommandBoundary Boundary = new global::Lokad.Cli.CommandBoundary(null, @"mode", 'm', new global::Lokad.Cli.CommandBoundary[] {  }, null, new char[] { 'e' }, new string[] { @"code" }, false);
    }

    public static global::Test.TokenizationOptions Parse(global::System.Collections.Generic.IReadOnlyList<string> arguments)
    {
        return ParseTokenizedCore__Cli(TokenizeCore__Cli(arguments));
    }

    public static global::Lokad.Cli.TokenizedArguments Tokenize(global::System.Collections.Generic.IReadOnlyList<string> arguments)
    {
        return TokenizeCore__Cli(arguments);
    }

    static bool global::Lokad.Cli.ICliParsed<global::Test.TokenizationOptions>.IsHelpRequested(global::Lokad.Cli.TokenizedArguments arguments)
    {
        if (arguments == null) throw new global::System.ArgumentNullException(nameof(arguments));

        return arguments.IsHelpRequested(OptionNames__Cli.HelpShort, OptionNames__Cli.HelpLong, OptionNames__Cli.Boundary);
    }

    public static global::Test.TokenizationOptions ParseTokenized(global::Lokad.Cli.TokenizedArguments arguments)
    {
        if (arguments == null) throw new global::System.ArgumentNullException(nameof(arguments));

        return ParseTokenizedCore__Cli(arguments);
    }

    static global::Lokad.Cli.CliHelp global::Lokad.Cli.ICliParsed<global::Test.TokenizationOptions>.Help()
    {
        return new global::Lokad.Cli.CliHelp(
            @"--mode",
            @"Tokenization mode.",
            new global::Lokad.Cli.CliHelpEntry[] { new global::Lokad.Cli.CliHelpEntry(@"<number...>", @"<number...>", @"Numbers."), new global::Lokad.Cli.CliHelpEntry(@"<label>", @"<label>", @"Label.") },
            new global::Lokad.Cli.CliHelpEntry[] { new global::Lokad.Cli.CliHelpEntry(@"mode|m", @"-m, --mode", @"Tokenization mode."), new global::Lokad.Cli.CliHelpEntry(@"from-ctor|c", @"-c, --from-ctor <arg>", @"Constructor property value."), new global::Lokad.Cli.CliHelpEntry(@"raw-param|p", @"-p, --raw-param <arg>", @"Raw constructor parameter."), new global::Lokad.Cli.CliHelpEntry(@"verbose,chatty|v,V", @"-v, -V, --verbose, --chatty", @"Enable verbose output."), new global::Lokad.Cli.CliHelpEntry(@"||#", @"-<number>", @"Numeric depth."), new global::Lokad.Cli.CliHelpEntry(@"field|f", @"-f, --field <arg>", @"Field value."), new global::Lokad.Cli.CliHelpEntry(@"optional|", @"--optional <arg>", @"Optional reference value."), new global::Lokad.Cli.CliHelpEntry(@"format|o", @"-o[style], --format[=style]", @"Optional attached value."), new global::Lokad.Cli.CliHelpEntry(@"flag-value|", @"--flag-value[=bool]", @"Optional flag values."), new global::Lokad.Cli.CliHelpEntry(@"code|e", @"-e, --code <arg>", @"Code boundary."), new global::Lokad.Cli.CliHelpEntry(@"help|h", @"-h, --help", @"Help.") },
            global::System.Array.Empty<global::Lokad.Cli.CliHelp>());
    }

    private static global::Lokad.Cli.TokenizedArguments TokenizeCore__Cli(global::System.Collections.Generic.IReadOnlyList<string> arguments)
    {
        return global::Lokad.Cli.ArgumentTokenizer.Tokenize(
            arguments,
            OptionNames__Cli.Short,
            OptionNames__Cli.Long,
            true,
            global::Lokad.Cli.ShortOptionSyntax.AttachedValues,
            false,
            true, OptionNames__Cli.Boundary);
    }

    private static global::Test.TokenizationOptions ParseTokenizedCore__Cli(global::Lokad.Cli.TokenizedArguments tokenized)
    {
        tokenized.SelectDiscriminator(@"mode", 'm');

        // Discrimination
        _ = tokenized;

        // Binding
        global::Test.SnapshotReferenceValue<string?>? arg0Value = default;
        global::System.Collections.Generic.List<int> arg1Value = new();
        bool arg2Value = default;
        var arg3Seen = false;
        int arg3Value = default;
        global::System.Collections.Generic.List<string> arg4Value = new();
        global::Test.SnapshotReferenceValue<string?>? arg5Value = default;
        global::System.Collections.Generic.List<int> arg6Value = new();
        string? arg7Value = default;
        global::Lokad.Cli.OptionalValue<global::Test.SnapshotReferenceValue<string?>?> arg8Value = default;
        global::System.Collections.Generic.List<global::Lokad.Cli.OptionalValue<bool?>> arg9Value = new();
        string? arg10Value = default;
        var arg11Seen = false;
        bool arg11Value = default;
        var positionalIndex = 0;
        global::Lokad.Cli.ITokenizedArguments? current;
        while ((current = tokenized.Peek()) != null)
        {
            if (!(current is global::Lokad.Cli.ValueArg) && !(current is global::Lokad.Cli.LiteralArg))
                tokenized.Shift();
            if (current is global::Lokad.Cli.LongArg || current is global::Lokad.Cli.LongArgWithValue ||
                current is global::Lokad.Cli.ShortArgSet || current is global::Lokad.Cli.ShortArgWithValue ||
                current is global::Lokad.Cli.NumericShortArg)
            {
                if (positionalIndex == 0 && arg6Value.Count > 0)
                    positionalIndex++;
            }
            switch (current)
            {
                case global::Lokad.Cli.LongArgWithValue longArgWithValue:
                    if (longArgWithValue.Name == @"from-ctor")
                    {
                        arg0Value = ParseCustom__Cli<global::Test.SnapshotReferenceValue<string?>>(longArgWithValue.Value, @"--from-ctor");
                        break;
                    }
                    if (longArgWithValue.Name == @"raw-param")
                    {
                        arg1Value.Add(ParseInt32__Cli(longArgWithValue.Value, @"--raw-param"));
                        break;
                    }
                    if (longArgWithValue.Name == @"field")
                    {
                        arg4Value.Add(longArgWithValue.Value);
                        break;
                    }
                    if (longArgWithValue.Name == @"optional")
                    {
                        arg5Value = ParseCustom__Cli<global::Test.SnapshotReferenceValue<string?>>(longArgWithValue.Value, @"--optional");
                        break;
                    }
                    if (longArgWithValue.Name == @"format")
                    {
                        arg8Value = new global::Lokad.Cli.OptionalValue<global::Test.SnapshotReferenceValue<string?>?>(ParseCustom__Cli<global::Test.SnapshotReferenceValue<string?>>(longArgWithValue.Value, @"--format"));
                        break;
                    }
                    if (longArgWithValue.Name == @"flag-value")
                    {
                        arg9Value.Add(new global::Lokad.Cli.OptionalValue<bool?>(ParseCustom__Cli<bool>(longArgWithValue.Value, @"--flag-value")));
                        break;
                    }
                    if (longArgWithValue.Name == @"code")
                    {
                        arg10Value = longArgWithValue.Value;
                        break;
                    }
                    throw new global::Lokad.Cli.ParseException($"unexpected option `--{longArgWithValue.Name}`");
                case global::Lokad.Cli.LongArg longArg:
                    if (longArg.Name == @"from-ctor")
                    {
                        var valueToken = tokenized.Shift();
                        if (!(valueToken is global::Lokad.Cli.ValueArg optionValue))
                            throw new global::Lokad.Cli.ParseException(@"option `--from-ctor` expects a value");
                        arg0Value = ParseCustom__Cli<global::Test.SnapshotReferenceValue<string?>>(optionValue.Value, @"--from-ctor");
                        break;
                    }
                    if (longArg.Name == @"raw-param")
                    {
                        var valueToken = tokenized.Shift();
                        if (!(valueToken is global::Lokad.Cli.ValueArg optionValue))
                            throw new global::Lokad.Cli.ParseException(@"option `--raw-param` expects a value");
                        arg1Value.Add(ParseInt32__Cli(optionValue.Value, @"--raw-param"));
                        break;
                    }
                    if (longArg.Name == @"verbose" || longArg.Name == @"chatty")
                    {
                        arg2Value = true;
                        break;
                    }
                    if (longArg.Name == @"field")
                    {
                        var valueToken = tokenized.Shift();
                        if (!(valueToken is global::Lokad.Cli.ValueArg optionValue))
                            throw new global::Lokad.Cli.ParseException(@"option `--field` expects a value");
                        arg4Value.Add(optionValue.Value);
                        break;
                    }
                    if (longArg.Name == @"optional")
                    {
                        var valueToken = tokenized.Shift();
                        if (!(valueToken is global::Lokad.Cli.ValueArg optionValue))
                            throw new global::Lokad.Cli.ParseException(@"option `--optional` expects a value");
                        arg5Value = ParseCustom__Cli<global::Test.SnapshotReferenceValue<string?>>(optionValue.Value, @"--optional");
                        break;
                    }
                    if (longArg.Name == @"format")
                    {
                        arg8Value = global::Lokad.Cli.OptionalValue<global::Test.SnapshotReferenceValue<string?>?>.Bare;
                        break;
                    }
                    if (longArg.Name == @"flag-value")
                    {
                        arg9Value.Add(global::Lokad.Cli.OptionalValue<bool?>.Bare);
                        break;
                    }
                    if (longArg.Name == @"code")
                    {
                        var valueToken = tokenized.Shift();
                        if (!(valueToken is global::Lokad.Cli.ValueArg optionValue))
                            throw new global::Lokad.Cli.ParseException(@"option `--code` expects a value");
                        arg10Value = optionValue.Value;
                        break;
                    }
                    if (longArg.Name == @"help")
                    {
                        if (arg11Seen)
                            throw new global::Lokad.Cli.ParseException(@"duplicate option `--help`");
                        arg11Seen = true;
                        arg11Value = true;
                        break;
                    }
                    if (tokenized.IsSelectedLongOption(longArg.Name))
                        break;
                    throw new global::Lokad.Cli.ParseException($"unexpected option `--{longArg.Name}`");
                case global::Lokad.Cli.ShortArgWithValue shortArgWithValue:
                    if (shortArgWithValue.Name == 'c')
                    {
                        arg0Value = ParseCustom__Cli<global::Test.SnapshotReferenceValue<string?>>(shortArgWithValue.Value, @"-c");
                        break;
                    }
                    if (shortArgWithValue.Name == 'p')
                    {
                        arg1Value.Add(ParseInt32__Cli(shortArgWithValue.Value, @"-p"));
                        break;
                    }
                    if (shortArgWithValue.Name == 'f')
                    {
                        arg4Value.Add(shortArgWithValue.Value);
                        break;
                    }
                    if (shortArgWithValue.Name == 'o')
                    {
                        arg8Value = new global::Lokad.Cli.OptionalValue<global::Test.SnapshotReferenceValue<string?>?>(ParseCustom__Cli<global::Test.SnapshotReferenceValue<string?>>(shortArgWithValue.Value, @"-o"));
                        break;
                    }
                    if (shortArgWithValue.Name == 'e')
                    {
                        arg10Value = shortArgWithValue.Value;
                        break;
                    }
                    throw new global::Lokad.Cli.ParseException($"unexpected option `-{shortArgWithValue.Name}`");
                case global::Lokad.Cli.ShortArgSet shortArgSet:
                    foreach (var shortOption in shortArgSet.Options)
                    {
                        if (shortOption == 'c')
                        {
                            var valueToken = tokenized.Shift();
                            if (!(valueToken is global::Lokad.Cli.ValueArg optionValue))
                                throw new global::Lokad.Cli.ParseException(@"option `-c` expects a value");
                            arg0Value = ParseCustom__Cli<global::Test.SnapshotReferenceValue<string?>>(optionValue.Value, @"-c");
                            continue;
                        }
                        if (shortOption == 'p')
                        {
                            var valueToken = tokenized.Shift();
                            if (!(valueToken is global::Lokad.Cli.ValueArg optionValue))
                                throw new global::Lokad.Cli.ParseException(@"option `-p` expects a value");
                            arg1Value.Add(ParseInt32__Cli(optionValue.Value, @"-p"));
                            continue;
                        }
                        if (shortOption == 'v' || shortOption == 'V')
                        {
                            arg2Value = true;
                            continue;
                        }
                        if (shortOption == 'f')
                        {
                            var valueToken = tokenized.Shift();
                            if (!(valueToken is global::Lokad.Cli.ValueArg optionValue))
                                throw new global::Lokad.Cli.ParseException(@"option `-f` expects a value");
                            arg4Value.Add(optionValue.Value);
                            continue;
                        }
                        if (shortOption == 'o')
                        {
                            arg8Value = global::Lokad.Cli.OptionalValue<global::Test.SnapshotReferenceValue<string?>?>.Bare;
                            continue;
                        }
                        if (shortOption == 'e')
                        {
                            var valueToken = tokenized.Shift();
                            if (!(valueToken is global::Lokad.Cli.ValueArg optionValue))
                                throw new global::Lokad.Cli.ParseException(@"option `-e` expects a value");
                            arg10Value = optionValue.Value;
                            continue;
                        }
                        if (shortOption == 'h')
                        {
                            if (arg11Seen)
                                throw new global::Lokad.Cli.ParseException(@"duplicate option `-h`");
                            arg11Seen = true;
                            arg11Value = true;
                            continue;
                        }
                        if (tokenized.IsSelectedShortOption(shortOption))
                            continue;
                        throw new global::Lokad.Cli.ParseException($"unexpected option `-{shortOption}`");
                    }
                    break;
                case global::Lokad.Cli.NumericShortArg numericShortArg:
                    {
                        arg3Value = ParseInt32__Cli(numericShortArg.Value, "-" + numericShortArg.Value);
                        arg3Seen = true;
                        break;
                    }
                case global::Lokad.Cli.ValueArg:
                case global::Lokad.Cli.LiteralArg:
                    var positionalValue = current is global::Lokad.Cli.ValueArg valueArg ? valueArg.Value : ((global::Lokad.Cli.LiteralArg)current).Value;
                    if (current is global::Lokad.Cli.ValueArg && tokenized.MaybeSkipPositional(positionalValue))
                    {
                        tokenized.Shift();
                        break;
                    }
                    if (positionalIndex == 0)
                    {
                        if (TryParseInt32__Cli(positionalValue, out var parsedElement))
                        {
                            tokenized.Shift();
                            arg6Value.Add(parsedElement);
                            break;
                        }
                        positionalIndex++;
                        break;
                    }
                    if (positionalIndex == 1)
                    {
                        tokenized.Shift();
                        arg7Value = positionalValue;
                        positionalIndex++;
                        break;
                    }
                    tokenized.Shift();
                    throw new global::Lokad.Cli.ParseException($"unexpected argument `{positionalValue}`");
                default:
                    throw new global::Lokad.Cli.ParseException($"unexpected token type `{current.GetType().Name}`");
            }
        }

        if (arg0Value is null)
            throw new global::Lokad.Cli.ParseException(@"missing option `--from-ctor`");

        if (arg7Value is null)
            throw new global::Lokad.Cli.ParseException("missing argument");

        return new global::Test.TokenizationOptions((global::Test.SnapshotReferenceValue<string?>)(arg0Value), (global::System.ReadOnlyMemory<int>)(new global::System.ReadOnlyMemory<int>(arg1Value.ToArray())))
        {
            Verbose = arg2Value,
            Depth = arg3Seen ? arg3Value : default(global::System.Nullable<int>),
            Field = arg4Value.ToArray(),
            Optional = arg5Value,
            Numbers = arg6Value.ToArray(),
            Label = arg7Value,
            Format = arg8Value,
            FlagValues = arg9Value.ToArray(),
            Code = arg10Value,
            Help = arg11Value,
        };
    }


    private static int ParseInt32__Cli(string value, string label)
    {
        if (TryParseInt32__Cli(value, out var parsed))
            return parsed;

        throw new global::Lokad.Cli.ParseException($"invalid value `{value}` for `{label}`");
    }

    private static bool TryParseInt32__Cli(string value, out int parsed)
    {
        return global::System.Int32.TryParse(value, global::System.Globalization.NumberStyles.Integer, global::System.Globalization.CultureInfo.InvariantCulture, out parsed);
    }

    private static TValue ParseCustom__Cli<TValue>(string value, string label)
        where TValue : global::System.IParsable<TValue>
    {
        if (TryParseCustom__Cli<TValue>(value, out var parsed))
            return parsed;

        throw new global::Lokad.Cli.ParseException($"invalid value `{value}` for `{label}`");
    }

    private static bool TryParseCustom__Cli<TValue>(string value, [global::System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out TValue parsed)
        where TValue : global::System.IParsable<TValue>
    {
        return TValue.TryParse(value, null, out parsed);
    }

}
