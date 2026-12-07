using DooDesch.Localization;

namespace Hash.Terminal
{
    /// <summary>What the terminal knows about one console command.</summary>
    public sealed class CommandInfo
    {
        public CommandInfo(string word, string description, string usage, string signature,
                           string source, bool isVanilla)
        {
            Word = word ?? "";
            Description = description ?? "";
            Usage = usage ?? "";
            Signature = signature ?? "";
            Source = source ?? "";
            IsVanilla = isVanilla;
        }

        /// <summary>The word typed to run it, lower-case.</summary>
        public string Word { get; }

        /// <summary>The game's own one-line description. Often empty for a mod's command.</summary>
        public string Description { get; }

        /// <summary>The game's own example, verbatim. Kept because it is the only place some commands say what
        /// their arguments look like.</summary>
        public string Usage { get; }

        /// <summary>The argument shape as the terminal shows it - <c>give &lt;item&gt; [quantity]</c>. Derived, not
        /// read: the game exposes no parameter names at all.</summary>
        public string Signature { get; }

        /// <summary>Who supplies it: "Vanilla", or a mod's name and version.</summary>
        public string Source { get; }

        public bool IsVanilla { get; }

        /// <summary>The mod that supplied the command, whose own translations word its description. Null for vanilla
        /// and for hash itself.</summary>
        internal System.Reflection.Assembly Owner { get; init; }

        /// <summary>The description as the player reads it: the owning mod's translation when it ships one.
        /// <see cref="Description"/> stays English for matching and for the Needle model.</summary>
        internal string DisplayDescription => Owner == null ? Description : L10n.TFor(Owner, Description);
    }

    /// <summary>One candidate value for one argument - an item id, a property code, an NPC.</summary>
    public readonly struct ArgValue
    {
        public ArgValue(string value, string source, bool isVanilla)
        {
            Value = value ?? "";
            Source = source ?? "";
            IsVanilla = isVanilla;
        }

        public string Value { get; }

        /// <summary>Which mod put this value in the game. Vanilla items say "Vanilla".</summary>
        public string Source { get; }

        public bool IsVanilla { get; }
    }

    /// <summary>How a transcript line is coloured, and what it means.</summary>
    public enum LineKind
    {
        /// <summary>The prompt and the line the player submitted, echoed back.</summary>
        Echo,

        /// <summary>Ordinary output.</summary>
        Out,

        /// <summary>A warning the command produced. Most vanilla failures are warnings, not errors.</summary>
        Warn,

        /// <summary>An error, or the terminal refusing something.</summary>
        Error,

        /// <summary>Framing the player did not ask for - a header, a hint, a separator.</summary>
        Dim,
    }

    /// <summary>One line of the transcript.</summary>
    public readonly struct OutputLine
    {
        public OutputLine(LineKind kind, string text)
        {
            Kind = kind;
            Text = text ?? "";
        }

        public LineKind Kind { get; }

        public string Text { get; }

        public static OutputLine Echo(string text) => new OutputLine(LineKind.Echo, text);

        public static OutputLine Out(string text) => new OutputLine(LineKind.Out, text);

        public static OutputLine Warn(string text) => new OutputLine(LineKind.Warn, text);

        public static OutputLine Error(string text) => new OutputLine(LineKind.Error, text);

        public static OutputLine Dim(string text) => new OutputLine(LineKind.Dim, text);
    }

    /// <summary>One completed Needle turn before the session decides whether it may run.</summary>
    public sealed class NaturalCommandTranslation
    {
        public NaturalCommandTranslation(IReadOnlyList<string> commands, double? confidence, string error = null,
                                         bool proven = false, string reasoning = null, double? prefillTps = null,
                                         double? decodeTps = null, double? peakRamMb = null,
                                         bool constrained = false)
        {
            Commands = commands ?? Array.Empty<string>();
            Confidence = confidence;
            Error = error ?? "";
            Proven = proven;
            Reasoning = reasoning ?? "";
            PrefillTps = prefillTps;
            DecodeTps = decodeTps;
            PeakRamMb = peakRamMb;
            Constrained = constrained;
        }

        /// <summary>
        /// The same turn, marked as having come from the constrained retry.
        ///
        /// Whether the retry ran is decided after the answer has been parsed, so it cannot be a constructor
        /// argument at any of the seven places a turn is built.
        /// </summary>
        public NaturalCommandTranslation AsConstrained() =>
            Constrained
                ? this
                : new NaturalCommandTranslation(Commands, Confidence, Error, Proven, Reasoning, PrefillTps,
                                                DecodeTps, PeakRamMb, constrained: true);

        public IReadOnlyList<string> Commands { get; }

        public double? Confidence { get; }

        public string Error { get; }

        /// <summary>
        /// True only when Hash itself derived every command and argument from the live catalogue. Native model
        /// confidence is never proof and therefore can never set this flag.
        /// </summary>
        public bool Proven { get; }

        public string Reasoning { get; }

        public double? PrefillTps { get; }

        public double? DecodeTps { get; }

        public double? PeakRamMb { get; }

        /// <summary>
        /// True when this answer came from the second pass, against a single command's full schema.
        ///
        /// The name is historical and was misleading: both passes call the same engine function, and neither
        /// turns decoding constraints on or off. What changes is the toolset - one command with its argument
        /// schema and live values instead of the whole catalogue with none.
        /// </summary>
        public bool Constrained { get; }
    }

    /// <summary>What happened when Hash executed one translated call, fed back when context is retained.</summary>
    public readonly struct NaturalCommandExecution
    {
        public NaturalCommandExecution(string command, bool success, string output)
        {
            Command = command ?? "";
            Success = success;
            Output = output ?? "";
        }

        public string Command { get; }

        public bool Success { get; }

        public string Output { get; }
    }

    /// <summary>Where a suggestion came from, which decides how its row is drawn and what accepting it does.</summary>
    public enum SuggestionKind
    {
        /// <summary>A command word. Accepting it replaces the first token and adds a space.</summary>
        Command,

        /// <summary>A value for the argument under the caret. Accepting it replaces that token.</summary>
        Argument,

        /// <summary>A line the player ran before. Accepting it replaces the WHOLE prompt - it is not a token.</summary>
        History,
    }

    /// <summary>One row of the suggestion block.</summary>
    public readonly struct Suggestion
    {
        public Suggestion(SuggestionKind kind, string value, string source, bool isVanilla, int score)
        {
            Kind = kind;
            Value = value ?? "";
            Source = source ?? "";
            IsVanilla = isVanilla;
            Score = score;
        }

        public SuggestionKind Kind { get; }

        public string Value { get; }

        /// <summary>The label in the right-hand column: a mod name, "Vanilla", or "History".</summary>
        public string Source { get; }

        public bool IsVanilla { get; }

        /// <summary>How well the value matched what was typed. Used to keep usage ranking inside its band.</summary>
        public int Score { get; }
    }
}
