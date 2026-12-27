using System.Reflection;
using System.Text.RegularExpressions;
using ArchUnitNET.Loader;
using Contributions.App.Core.Writing;
using Contributions.App.General;
using Fluxor;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Xunit;
using Architecture = ArchUnitNET.Domain.Architecture;
using Type = System.Type;

namespace Contributions.Tests
{
    /// The checks of the picture. Each also runs on a planted breach.
    public sealed class PictureRules
    {
        private static readonly Assembly App = typeof(AppSetup).Assembly;
        private static readonly Assembly Shell = typeof(Shell.Root).Assembly;
        private static readonly Assembly Planted = typeof(PictureRules).Assembly;

        private static readonly Architecture Built = new ArchLoader().LoadAssemblies(App, Shell, Planted).Build();

        private static readonly Regex Owned = new(@"^Contributions\.(?:App|Shell|Planted\w*)\.(?<kind>Features|Parts)\.(?<name>\w+)");

        [Fact]
        public void Features_and_parts_do_not_know_each_other() => Breaches("Contributions.App", "Contributions.Shell").ShouldBeEmpty();

        [Theory]
        [InlineData("PlantedFeatureKnowsFeature")]
        [InlineData("PlantedFeatureKnowsPart")]
        [InlineData("PlantedPartKnowsFeature")]
        [InlineData("PlantedPartKnowsPart")]
        public void A_planted_acquaintance_is_found(string planted) => Breaches($"Contributions.{planted}").ShouldNotBeEmpty();

        /// The rows the outline draws sign up for their looks; the outline itself says which rows there are and names no look.
        [Fact]
        public void The_outline_does_not_know_that_rows_have_looks() => OutlineNamesLooks("Contributions.App", "Contributions.Shell").ShouldBeEmpty();

        [Fact]
        public void A_planted_outline_that_asks_for_looks_is_found() => OutlineNamesLooks("Contributions.PlantedOutline").ShouldNotBeEmpty();

        [Fact]
        public void Decorations_does_not_know_which_rows_there_are() => DecorationsNamesRows("Contributions.App").ShouldBeEmpty();

        [Fact]
        public void Planted_decorations_that_ask_for_the_rows_are_found() => DecorationsNamesRows("Contributions.PlantedDecorations").ShouldNotBeEmpty();

        /// So the forms of command, view and decoration name nobody who uses them.
        [Fact]
        public void Whoever_is_neither_knows_neither() => Outsiders("Contributions.App", "Contributions.Shell").ShouldBeEmpty();

        [Fact]
        public void A_planted_form_that_knows_its_contributor_is_found() => Outsiders("Contributions.PlantedForm").ShouldNotBeEmpty();

        [Fact]
        public void The_list_at_the_start_knows_entries_only() => ListKnowsMore("Contributions.Shell").ShouldBeEmpty();

        [Fact]
        public void A_planted_list_that_knows_more_is_found() => ListKnowsMore("Contributions.PlantedList").ShouldNotBeEmpty();

        [Fact]
        public void Components_do_not_reference_the_Domain() => References(Shell, "Contributions.Domain").ShouldBeFalse();

        [Fact]
        public void The_tests_do_reference_it_so_the_check_can_fail() => References(Planted, "Contributions.Domain").ShouldBeTrue();

        /// A contributor lives in App, so without Blazor there it cannot bring markup.
        [Fact]
        public void Contributions_cannot_bring_markup()
        {
            App.GetReferencedAssemblies().ShouldNotContain(name => name.Name!.StartsWith("Microsoft.AspNetCore"));
            ContributorsIn(Shell).ShouldBeEmpty();
        }

        [Fact]
        public void A_planted_contributor_among_the_components_is_found() => ContributorsIn(Planted).ShouldContain("DrawingDecorator");

        [Fact]
        public void A_view_is_data() => ViewsThatHoldMore(App).ShouldBeEmpty();

        [Fact]
        public void A_planted_view_that_holds_a_state_is_found() => ViewsThatHoldMore(Planted).ShouldBe(["LivingView"]);

        /// One exception: a place has to look up what fills it.
        [Fact]
        public void Only_a_place_fetches_without_being_smart() => Fetching(Shell).ShouldBe(["Place"]);

        [Fact]
        public void A_planted_component_that_fetches_is_found() => Fetching(Planted).ShouldBe(["FetchingRow"]);

        [Fact]
        public void No_component_works_from_two_states() => SeveralStates(Shell).ShouldBeEmpty();

        [Fact]
        public void A_planted_component_with_two_states_is_found() => SeveralStates(Planted).ShouldBe(["TwoStates"]);

        [Fact]
        public void A_slice_only_calculates() => SlicesWithAWayOut("Contributions.App").ShouldBeEmpty();

        [Fact]
        public void A_planted_slice_that_reaches_the_tree_store_is_found() => SlicesWithAWayOut("Contributions.PlantedSlice").ShouldNotBeEmpty();

        [Fact]
        public void No_reducer_or_effect_lacks_its_attribute() => WithoutAttribute(App).ShouldBeEmpty();

        [Fact]
        public void A_planted_forgotten_attribute_is_found() => WithoutAttribute(Planted).ShouldBe(["ForgetfulReducers.On", "ForgetfulEffects.Handle"], ignoreOrder: true);

        /// Nobody can forget to say that something was opened or closed any more; to hear Back can still be forgotten.
        [Fact]
        public void Whoever_has_something_open_hears_Back() => DeafToBack(App).ShouldBeEmpty();

        [Fact]
        public void A_planted_one_that_does_not_is_found() => DeafToBack(Planted).ShouldBe(["NeverCloses"]);

        [Fact]
        public void The_core_knows_no_feature_and_no_part() => TheCoreKnows("Contributions.App", "Contributions.Shell").ShouldBeEmpty();

        [Fact]
        public void A_planted_core_that_knows_a_feature_is_found() => TheCoreKnows("Contributions.PlantedLine").ShouldNotBeEmpty();

        [Fact]
        public void Three_features_write_and_two_parts_ask_whether_somebody_writes() =>
            KnowTheLine("Contributions.App", "Contributions.Shell").ShouldBe(["Features.Capture", "Features.Focus", "Features.Outline", "Parts.Overlays", "Parts.Panes"], ignoreOrder: true);

        [Fact]
        public void A_planted_other_one_that_knows_the_line_is_found() => KnowTheLine("Contributions.PlantedWriter").ShouldBe(["Features.Search"]);

        /// A state reports while the next one still has to take the same event; the keyboard then lands in the row selected before.
        [Fact]
        public void The_panes_tell_after_the_event_and_not_when_their_state_changes() => TellsFromAState(Shell).ShouldBeEmpty();

        [Fact]
        public void Planted_panes_that_tell_from_their_state_are_found() => TellsFromAState(Planted).ShouldBe(["TooEarlyPanes"]);

        [Fact]
        public void Only_adapters_reach_the_browser() => ReachesTheBrowser("Contributions.App", "Contributions.Shell").ShouldBeEmpty();

        [Fact]
        public void A_planted_component_that_reaches_the_browser_is_found() => ReachesTheBrowser("Contributions.PlantedBrowser").ShouldNotBeEmpty();

        /// The pile of a pane is kept once: others ask what shows, or keep a name.
        [Fact]
        public void Only_the_panes_keep_pages() => KeepPages(App).ShouldBe(["PanesState"]);

        [Fact]
        public void A_planted_state_that_keeps_pages_too_is_found() => KeepPages(Planted).ShouldBe(["SecondPile"]);

        /// Events go in, and listeners write: a component that wrote itself would do so before the states have taken its event.
        [Fact]
        public void No_component_reaches_the_keeper_of_the_line() => Components(Shell).Where(component => Injected(component).Any(property => property.PropertyType == typeof(LineKeeper))).ShouldBeEmpty();

        [Fact]
        public void A_planted_component_that_writes_itself_is_found() => Components(Planted).Where(component => Injected(component).Any(property => property.PropertyType == typeof(LineKeeper))).Select(component => component.Name).ShouldBe(["WritingRow"]);

        /// Whoever reads whether sorting is on asks each time; a list of who can say it is all they hold.
        [Fact]
        public void Nobody_keeps_a_copy_of_whether_sorting_is_on() => HearsSorting("Contributions.App", "Contributions.Shell").ShouldBeEmpty();

        [Fact]
        public void A_planted_one_that_follows_its_beginning_is_found() => HearsSorting("Contributions.PlantedSorting").ShouldNotBeEmpty();

        /// Taking part in the event that sorting began or ended is the only way to a copy: a slice cannot ask.
        private static List<string> HearsSorting(params string[] namespaces) =>
        [
            .. Uses(namespaces).Where(use => use.To is "Contributions.App.Features.MultiSelect.TickingBegan" or "Contributions.App.Features.MultiSelect.TickingEnded" || (use.From.EndsWith("Reducers") && use.To == typeof(ISorting).FullName))
                .Where(use => !Regex.IsMatch(use.From, @"^Contributions\.(App|Shell)\.(Features\.MultiSelect|Harness)\."))
                .Select(use => $"{use.From} -> {use.To}"),
        ];

        private static List<string> KeepPages(Assembly assembly) =>
        [
            .. assembly.GetTypes().Where(type => type.BaseType is { IsGenericType: true } parent && parent.GetGenericTypeDefinition() == typeof(Feature<>))
                .Select(type => type.BaseType!.GetGenericArguments()[0])
                .Where(state => Within(state, []).Contains(typeof(Page))).Select(state => state.Name),
        ];

        /// The type, what its properties are made of, and what stands in their angle brackets.
        private static HashSet<Type> Within(Type type, HashSet<Type> seen)
        {
            if (seen.Add(type))
            {
                var inside = type.GetGenericArguments().Concat(type.Namespace?.StartsWith("Contributions") == true ? type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Select(property => property.PropertyType) : []);
                inside.ToList().ForEach(one => Within(one, seen));
            }

            return seen;
        }

        private static List<string> DeafToBack(Assembly assembly) =>
        [
            .. assembly.GetTypes().Where(type => type.IsClass && !type.IsNested && type.IsAssignableTo(typeof(IOpenThings)))
                .Where(type => !MethodsIn(assembly, type.Namespace!).Any(method => method.IsDefined(typeof(EffectMethodAttribute), false) && Takes(method, typeof(BackFor))))
                .Select(type => type.Name),
        ];

        private static List<string> TheCoreKnows(params string[] namespaces) =>
            [.. Uses(namespaces).Where(use => use.From.Contains(".Core.") && Owned.IsMatch(use.To)).Select(use => $"{use.From} -> {use.To}")];

        private static List<string> KnowTheLine(params string[] namespaces) =>
            [.. Uses(namespaces).Where(use => use.To.Contains(".Core.Writing.") && Owned.IsMatch(use.From)).Select(use => $"{Owned.Match(use.From).Groups["kind"]}.{Owned.Match(use.From).Groups["name"]}").Distinct()];

        private static IEnumerable<MethodInfo> MethodsIn(Assembly assembly, string home) => assembly.GetTypes().Where(type => type.Namespace == home)
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly));

        private static bool Takes(MethodInfo method, Type happened) => method.GetParameters().Any(parameter => parameter.ParameterType == happened);

        private static List<string> TellsFromAState(Assembly assembly) =>
            [.. Components(assembly).Where(type => type.Namespace!.EndsWith("Parts.Panes")).Where(type => Injected(type).Any(property => property.PropertyType.IsAssignableTo(typeof(IStateChangedNotifier)))).Select(type => type.Name)];

        private static List<string> ReachesTheBrowser(params string[] namespaces) =>
        [
            .. Uses(namespaces).Where(use => use.To.StartsWith("Microsoft.JSInterop."))
                .Where(use => !Regex.IsMatch(use.From, @"\.(Adapters|Harness)\.") && !use.From.Contains("Program"))
                .Select(use => $"{use.From} -> {use.To}"),
        ];

        private static List<string> Breaches(params string[] namespaces) =>
            [.. Uses(namespaces).Where(use => IsBreach(Owned.Match(use.From), Owned.Match(use.To))).Select(use => $"{use.From} -> {use.To}")];

        private static bool IsBreach(Match from, Match to) =>
            from.Success && to.Success
            && (from.Groups["kind"].Value, from.Groups["name"].Value) != (to.Groups["kind"].Value, to.Groups["name"].Value);

        private static List<string> OutlineNamesLooks(params string[] namespaces) =>
        [
            .. Uses(namespaces)
                .Where(use => Regex.IsMatch(use.From, @"\.Features\.Outline\.") && !Regex.IsMatch(use.From, @"\.(Row|RowShell|Spots|TitleParts|OutlineEntry)\b"))
                .Where(use => Regex.IsMatch(use.To, @"^Contributions\.App\.(Parts\.Decorations\.|General\.(IDecorations|ISignedUp|IDecorator|Decoration|Mark|Highlight|WholeRow|Look|RowLook|Spot)$)"))
                .Select(use => $"{use.From} -> {use.To}"),
        ];

        private static List<string> DecorationsNamesRows(params string[] namespaces) =>
        [
            .. Uses(namespaces)
                .Where(use => use.From.Contains(".Parts.Decorations."))
                .Where(use => Regex.IsMatch(use.To, @"^Contributions\.App\.(Features\.|General\.(IViewSource|View|ViewRows|ViewRow|IPresence|Presence)$)"))
                .Select(use => $"{use.From} -> {use.To}"),
        ];

        /// The list is checked on its own; harness and start (which chooses what is drawn for the measurement) are no part of the picture.
        private static List<string> Outsiders(params string[] namespaces) =>
        [
            .. Uses(namespaces)
                .Where(use => !Owned.IsMatch(use.From) && Owned.IsMatch(use.To))
                .Where(use => !Regex.IsMatch(use.From, @"\.(AppEntries|Harness\.\w+)"))
                .Select(use => $"{use.From} -> {use.To}"),
        ];

        private static List<string> ListKnowsMore(string home) =>
            [.. Uses(home).Where(use => use.From == $"{home}.AppEntries" && Owned.IsMatch(use.To) && !use.To.EndsWith("Entry")).Select(use => use.To)];

        private static bool References(Assembly assembly, string other) => assembly.GetReferencedAssemblies().Any(name => name.Name == other);

        private static List<string> ContributorsIn(Assembly assembly) =>
            [.. assembly.GetTypes().Where(type => type.IsClass && (type.IsAssignableTo(typeof(IDecorator)) || type.IsAssignableTo(typeof(IViewSource)) || type.IsAssignableTo(typeof(View)) || type.IsAssignableTo(typeof(ICommandOffer))) && type.Name != "LivingView").Select(type => type.Name)];

        private static List<string> ViewsThatHoldMore(Assembly assembly) =>
        [
            .. assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(View)))
                .Where(type => type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Any(field => field.FieldType != typeof(string) && !field.FieldType.IsValueType))
                .Select(type => type.Name),
        ];

        private static List<string> SeveralStates(Assembly assembly) =>
            [.. Components(assembly).Where(component => Injected(component).Count(property => property.PropertyType.IsAssignableTo(typeof(IStateChangedNotifier))) > 1).Select(component => component.Name)];

        private static List<string> Fetching(Assembly assembly) =>
        [
            .. Components(assembly)
                .Where(component => !component.IsAssignableTo(typeof(Fluxor.Blazor.Web.Components.FluxorComponent)) && component.Namespace?.EndsWith("Harness") != true && component.Name is not ("TwoStates" or "TooEarlyPanes" or "BrowserRow" or "WritingRow"))
                .Where(component => Injected(component).Any())
                .Select(component => component.Name),
        ];

        private static IEnumerable<Type> Components(Assembly assembly) => assembly.GetTypes().Where(type => type.IsAssignableTo(typeof(ComponentBase)));

        private static IEnumerable<PropertyInfo> Injected(Type component) =>
            component.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(property => property.DeclaringType == component && property.IsDefined(typeof(InjectAttribute), false));

        private static List<string> SlicesWithAWayOut(string home) =>
        [
            .. Uses(home).Where(use => use.From.EndsWith("Reducers"))
                .Where(use => Regex.IsMatch(use.To, @"^Contributions\.App\.General\.(TreeStore|ITreeLog|INames)|^Fluxor\.(IDispatcher|IStore|IState`1)|^System\.Threading\.Tasks"))
                .Select(use => $"{use.From} -> {use.To}"),
        ];

        /// By shape, not by class name: takes and returns a state Fluxor keeps, or takes the dispatcher.
        private static List<string> WithoutAttribute(Assembly assembly)
        {
            var states = App.GetTypes()
                .Where(type => type.BaseType is { IsGenericType: true } parent && parent.GetGenericTypeDefinition() == typeof(Feature<>))
                .Select(type => type.BaseType!.GetGenericArguments()[0]).ToHashSet();
            return [.. assembly.GetTypes()
                .Where(type => !type.IsAssignableTo(typeof(IMiddleware)))
                .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
                .Where(method => Lacks(method, states))
                .Select(method => $"{method.DeclaringType!.Name}.{method.Name}")];
        }

        private static bool Lacks(MethodInfo method, HashSet<Type> states)
        {
            var parameters = method.GetParameters().Select(parameter => parameter.ParameterType).ToList();
            var reduces = method.IsStatic && states.Contains(method.ReturnType) && parameters.FirstOrDefault() == method.ReturnType;
            var acts = parameters.Contains(typeof(IDispatcher)) && method.ReturnType == typeof(Task);
            return (reduces && !method.IsDefined(typeof(ReducerMethodAttribute), false)) || (acts && !method.IsDefined(typeof(EffectMethodAttribute), false));
        }

        private static List<(string From, string To)> Uses(params string[] namespaces)
        {
            var types = Built.Types.Where(type => namespaces.Any(name => type.FullName.StartsWith(name + "."))).ToList();
            types.ShouldNotBeEmpty();
            return [.. types
                .SelectMany(type => type.Dependencies.SelectMany(dependency => dependency.TargetGenericArguments
                    .Select(argument => argument.Type.FullName)
                    .Append(dependency.Target.FullName)
                    .Select(target => (From: type.FullName, To: target))))
                .Distinct()];
        }
    }
}
