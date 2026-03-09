using Xunit;
using WpfMaster.App.ViewModels;
using WpfMaster.App.Models;
using System.Linq;

namespace WpfMaster.Tests
{
    /// <summary>
    /// Unit Tests — מילון מונחים (Glossary)
    /// בודקים: אתחול, סינון, פתיחת מונח, ניווט, חזרה
    /// </summary>
    public class GlossaryTests
    {
        private MainViewModel CreateVm() => new MainViewModel();

        // ── 1. אתחול ──────────────────────────────────────────
        [Fact]
        public void Glossary_IsInitialized_WithItems()
        {
            var vm = CreateVm();
            Assert.NotEmpty(vm.GlossaryItems);
        }

        [Fact]
        public void Glossary_HasAtLeast20Terms()
        {
            var vm = CreateVm();
            Assert.True(vm.GlossaryItems.Count >= 20,
                $"Expected ≥20 terms, got {vm.GlossaryItems.Count}");
        }

        [Fact]
        public void Glossary_AllItems_HaveTerm()
        {
            var vm = CreateVm();
            Assert.All(vm.GlossaryItems, item =>
                Assert.False(string.IsNullOrWhiteSpace(item.Term),
                    "GlossaryItem must have a Term"));
        }

        [Fact]
        public void Glossary_AllItems_HaveDefinition()
        {
            var vm = CreateVm();
            Assert.All(vm.GlossaryItems, item =>
                Assert.False(string.IsNullOrWhiteSpace(item.Definition),
                    $"'{item.Term}' is missing Definition"));
        }

        [Fact]
        public void Glossary_AllItems_HaveExtended()
        {
            var vm = CreateVm();
            Assert.All(vm.GlossaryItems, item =>
                Assert.False(string.IsNullOrWhiteSpace(item.Extended),
                    $"'{item.Term}' is missing Extended explanation"));
        }

        [Fact]
        public void Glossary_AllItems_HaveUnitTag()
        {
            var vm = CreateVm();
            Assert.All(vm.GlossaryItems, item =>
                Assert.False(string.IsNullOrWhiteSpace(item.UnitTag),
                    $"'{item.Term}' is missing UnitTag"));
        }

        [Fact]
        public void Glossary_ContainsExpectedTerms()
        {
            var vm = CreateVm();
            var terms = vm.GlossaryItems.Select(i => i.Term).ToList();

            var required = new[] { "XAML", "MVVM", "Grid", "DockPanel",
                                   "Data Binding", "RelayCommand", "ObservableCollection",
                                   "ResourceDictionary", "Style", "Margin" };
            foreach (var t in required)
                Assert.Contains(t, terms);
        }

        [Fact]
        public void Glossary_FilteredItems_InitiallyEqualsAll()
        {
            var vm = CreateVm();
            Assert.Equal(vm.GlossaryItems.Count, vm.FilteredGlossaryItems.Count);
        }

        // ── 2. חיפוש ──────────────────────────────────────────
        [Fact]
        public void Glossary_Search_ByTerm_ReturnsMatch()
        {
            var vm = CreateVm();
            vm.GlossarySearchText = "Grid";
            Assert.True(vm.FilteredGlossaryItems.Count >= 1,
                "Search 'Grid' should return at least 1 result");
            Assert.Contains(vm.FilteredGlossaryItems,
                i => i.Term.Contains("Grid", System.StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public void Glossary_Search_CaseInsensitive()
        {
            var vm = CreateVm();
            vm.GlossarySearchText = "xaml";
            Assert.Contains(vm.FilteredGlossaryItems,
                i => i.Term.Equals("XAML", System.StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public void Glossary_Search_EmptyString_ShowsAll()
        {
            var vm = CreateVm();
            vm.GlossarySearchText = "Grid";
            vm.GlossarySearchText = "";
            Assert.Equal(vm.GlossaryItems.Count, vm.FilteredGlossaryItems.Count);
        }

        [Fact]
        public void Glossary_Search_NoMatch_ReturnsEmpty()
        {
            var vm = CreateVm();
            vm.GlossarySearchText = "xyzzy_not_a_term_12345";
            Assert.Empty(vm.FilteredGlossaryItems);
        }

        [Fact]
        public void Glossary_Search_ByDefinition_ReturnsMatch()
        {
            var vm = CreateVm();
            // מחפש בתוכן ה-Definition
            var firstDef = vm.GlossaryItems.First().Definition.Split(' ').First();
            vm.GlossarySearchText = firstDef;
            Assert.True(vm.FilteredGlossaryItems.Count >= 1);
        }

        // ── 3. סינון לפי Unit ──────────────────────────────────
        [Fact]
        public void Glossary_UnitFilter_Unit1_ShowsOnlyUnit1()
        {
            var vm = CreateVm();
            vm.SetUnitFilterCommand.Execute("Unit 1");
            Assert.All(vm.FilteredGlossaryItems,
                i => Assert.Equal("Unit 1", i.UnitTag));
        }

        [Fact]
        public void Glossary_UnitFilter_Unit2_ShowsOnlyUnit2()
        {
            var vm = CreateVm();
            vm.SetUnitFilterCommand.Execute("Unit 2");
            Assert.All(vm.FilteredGlossaryItems,
                i => Assert.Equal("Unit 2", i.UnitTag));
        }

        [Fact]
        public void Glossary_UnitFilter_All_ShowsEverything()
        {
            var vm = CreateVm();
            vm.SetUnitFilterCommand.Execute("Unit 1");
            vm.SetUnitFilterCommand.Execute("הכל");
            Assert.Equal(vm.GlossaryItems.Count, vm.FilteredGlossaryItems.Count);
        }

        [Fact]
        public void Glossary_UnitFilter_ActiveUnitFilter_Updated()
        {
            var vm = CreateVm();
            vm.SetUnitFilterCommand.Execute("Unit 2");
            Assert.Equal("Unit 2", vm.ActiveUnitFilter);
        }

        [Fact]
        public void Glossary_SearchAndFilter_Combined()
        {
            var vm = CreateVm();
            vm.SetUnitFilterCommand.Execute("Unit 2");
            vm.GlossarySearchText = "Grid";
            // כל התוצאות צריכות להיות Unit 2
            // ולהכיל "Grid" ב-Term או ב-Definition
            Assert.True(vm.FilteredGlossaryItems.Count >= 1, "Should return at least 1 result");
            Assert.All(vm.FilteredGlossaryItems, i =>
            {
                Assert.Equal("Unit 2", i.UnitTag);
                bool termMatch = i.Term.Contains("Grid", System.StringComparison.OrdinalIgnoreCase);
                bool defMatch  = i.Definition.Contains("Grid", System.StringComparison.OrdinalIgnoreCase);
                Assert.True(termMatch || defMatch,
                    $"'{i.Term}' matched filter but doesn't contain 'Grid' in Term or Definition");
            });
        }

        // ── 4. פתיחת מונח (שכבה 2) ────────────────────────────
        [Fact]
        public void Glossary_OpenItem_SetsSelectedItem()
        {
            var vm = CreateVm();
            var item = vm.GlossaryItems.First(i => i.Term == "XAML");
            vm.OpenGlossaryItemCommand.Execute(item);
            Assert.Equal(item, vm.SelectedGlossaryItem);
        }

        [Fact]
        public void Glossary_OpenItem_SetsExpanded()
        {
            var vm = CreateVm();
            var item = vm.GlossaryItems.First();
            vm.OpenGlossaryItemCommand.Execute(item);
            Assert.True(vm.IsGlossaryExpanded);
        }

        [Fact]
        public void Glossary_OpenItem_SetsLastGlossaryTerm()
        {
            var vm = CreateVm();
            var item = vm.GlossaryItems.First(i => i.Term == "Grid");
            vm.OpenGlossaryItemCommand.Execute(item);
            Assert.Equal("Grid", vm.LastGlossaryTerm);
        }

        // ── 5. חזרה מפאנל המפורט ──────────────────────────────
        [Fact]
        public void Glossary_BackToList_ClearsExpanded()
        {
            var vm = CreateVm();
            var item = vm.GlossaryItems.First();
            vm.OpenGlossaryItemCommand.Execute(item);
            vm.BackToGlossaryListCommand.Execute(null);
            Assert.False(vm.IsGlossaryExpanded);
        }

        [Fact]
        public void Glossary_BackToList_ClearsSelectedItem()
        {
            var vm = CreateVm();
            vm.OpenGlossaryItemCommand.Execute(vm.GlossaryItems.First());
            vm.BackToGlossaryListCommand.Execute(null);
            Assert.Null(vm.SelectedGlossaryItem);
        }

        [Fact]
        public void Glossary_BackToList_GlossaryRemainsOpen()
        {
            var vm = CreateVm();
            vm.IsGlossaryOpen = true;
            vm.OpenGlossaryItemCommand.Execute(vm.GlossaryItems.First());
            vm.BackToGlossaryListCommand.Execute(null);
            Assert.True(vm.IsGlossaryOpen);
        }

        // ── 6. ניווט לשיעור (שכבה 3) ──────────────────────────
        [Fact]
        public void Glossary_NavigateToLesson_ClosesGlossary()
        {
            var vm = CreateVm();
            vm.IsGlossaryOpen = true;
            var item = vm.GlossaryItems.First(i => i.LessonId > 0);
            vm.NavigateToGlossaryLessonCommand.Execute(item);
            Assert.False(vm.IsGlossaryOpen);
        }

        [Fact]
        public void Glossary_NavigateToLesson_ClosesExpanded()
        {
            var vm = CreateVm();
            var item = vm.GlossaryItems.First(i => i.LessonId > 0);
            vm.OpenGlossaryItemCommand.Execute(item);
            vm.NavigateToGlossaryLessonCommand.Execute(item);
            Assert.False(vm.IsGlossaryExpanded);
        }

        [Fact]
        public void Glossary_NavigateToLesson_SetsLastTerm()
        {
            var vm = CreateVm();
            var item = vm.GlossaryItems.First(i => i.Term == "DockPanel");
            vm.NavigateToGlossaryLessonCommand.Execute(item);
            Assert.Equal("DockPanel", vm.LastGlossaryTerm);
        }

        // ── 7. Toggle ──────────────────────────────────────────
        [Fact]
        public void Glossary_Toggle_OpensWhenClosed()
        {
            var vm = CreateVm();
            vm.IsGlossaryOpen = false;
            vm.ToggleGlossaryCommand.Execute(null);
            Assert.True(vm.IsGlossaryOpen);
        }

        [Fact]
        public void Glossary_Toggle_ClosesWhenOpen()
        {
            var vm = CreateVm();
            vm.IsGlossaryOpen = true;
            vm.ToggleGlossaryCommand.Execute(null);
            Assert.False(vm.IsGlossaryOpen);
        }

        // ── 8. תקינות נתונים ────────────────────────────────────
        [Fact]
        public void Glossary_ItemsWithLessonId_HaveLessonTitle()
        {
            var vm = CreateVm();
            var itemsWithLesson = vm.GlossaryItems.Where(i => i.LessonId > 0);
            Assert.All(itemsWithLesson, i =>
                Assert.False(string.IsNullOrWhiteSpace(i.LessonTitle),
                    $"'{i.Term}' has LessonId={i.LessonId} but no LessonTitle"));
        }

        [Fact]
        public void Glossary_ItemsWithLessonId_HaveLessonPath()
        {
            var vm = CreateVm();
            Assert.All(vm.GlossaryItems.Where(i => i.LessonId > 0), i =>
                Assert.False(string.IsNullOrWhiteSpace(i.LessonPath),
                    $"'{i.Term}' has LessonId but no LessonPath"));
        }

        [Fact]
        public void Glossary_NoDuplicateTerms()
        {
            var vm = CreateVm();
            var terms = vm.GlossaryItems.Select(i => i.Term).ToList();
            var distinct = terms.Distinct().ToList();
            Assert.Equal(distinct.Count, terms.Count);
        }

        [Fact]
        public void Glossary_Unit1Items_Exist()
        {
            var vm = CreateVm();
            Assert.True(vm.GlossaryItems.Any(i => i.UnitTag == "Unit 1"),
                "Should have Unit 1 items");
        }

        [Fact]
        public void Glossary_Unit2Items_Exist()
        {
            var vm = CreateVm();
            Assert.True(vm.GlossaryItems.Any(i => i.UnitTag == "Unit 2"),
                "Should have Unit 2 items");
        }
    }
}
