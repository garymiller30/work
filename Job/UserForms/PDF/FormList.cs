using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using BrightIdeasSoftware;
using Interfaces;
using JobSpace.Models;

namespace JobSpace.UserForms.PDF
{
    public partial class FormList : Form
    {
        private sealed class MergeFileItem
        {
            public IFileSystemInfoExt File { get; }
            public string Name => File.Name;
            public string FullPath => File.FullName;
            public int GroupId { get; set; }
            public string GroupName => $"Група {GroupId}";

            public MergeFileItem(IFileSystemInfoExt file, int groupId = 1)
            {
                File = file;
                GroupId = groupId;
            }
        }

        public IEnumerable<IFileSystemInfoExt> ConvertFiles = Array.Empty<IFileSystemInfoExt>();
        public IEnumerable<IEnumerable<IFileSystemInfoExt>> ConvertFileGroups { get; private set; } = Array.Empty<IEnumerable<IFileSystemInfoExt>>();

        public FormList()
        {
            InitializeComponent();

            objectListView1.DragSource = new SimpleDragSource();
            objectListView1.DropSink = new RearrangingDropSink(false);

            objectListView1.ShowGroups = true;
            objectListView1.AlwaysGroupByColumn = olvColumnGroup;
            objectListView1.AlwaysGroupBySortOrder = SortOrder.Ascending;
            objectListView1.Sorting = SortOrder.None;

            olvColumnGroup.GroupKeyGetter = obj => ((MergeFileItem)obj).GroupId;
            olvColumnGroup.GroupKeyToTitleConverter = key => $"Група {key}";
            objectListView1.AboutToCreateGroups += ObjectListView1_AboutToCreateGroups;
            objectListView1.ModelDropped += ObjectListView1_ModelDropped;

            DialogResult = DialogResult.Cancel;
        }

        public FormList(IEnumerable<IFileSystemInfoExt> files): this()
        {
            AddFiles(files);
        }

        private List<MergeFileItem> GetItems()
        {
            return objectListView1.Objects?.Cast<MergeFileItem>().ToList() ?? new List<MergeFileItem>();
        }

        private void AddFiles(IEnumerable<IFileSystemInfoExt> files)
        {
            var items = files.Select(f => new MergeFileItem(f, 1)).ToArray();
            objectListView1.AddObjects(items);
            RefreshGroups();
        }

        private void AddFilePaths(IEnumerable<string> paths)
        {
            int targetGroupId = 1;
            if (objectListView1.SelectedObjects != null && objectListView1.SelectedObjects.Count > 0)
            {
                targetGroupId = objectListView1.SelectedObjects.Cast<MergeFileItem>().First().GroupId;
            }

            var items = paths
                .Where(File.Exists)
                .Select(p => new MergeFileItem(new FileSystemInfoExt(p), targetGroupId))
                .ToArray();

            if (items.Length > 0)
            {
                objectListView1.AddObjects(items);
                RefreshGroups();
            }
        }

        private void NormalizeGroupIds()
        {
            var items = GetItems();
            if (items.Count == 0) return;

            var mapping = new Dictionary<int, int>();
            int nextId = 1;
            foreach (var id in items.Select(x => x.GroupId).Distinct().OrderBy(x => x))
            {
                mapping[id] = nextId++;
            }

            foreach (var item in items)
            {
                item.GroupId = mapping[item.GroupId];
            }
        }

        private void RefreshGroups()
        {
            NormalizeGroupIds();
            objectListView1.BuildGroups();
            objectListView1.Refresh();
        }

        private void ObjectListView1_AboutToCreateGroups(object? sender, CreateGroupsEventArgs e)
        {
            if (e.Groups == null) return;

            foreach (OLVGroup group in e.Groups)
            {
                if (group.Items.Count > 0 && group.Items[0].RowObject is MergeFileItem firstItem)
                {
                    string mergedName = $"{Path.GetFileNameWithoutExtension(firstItem.Name)}_merged.pdf";
                    group.Header = $"Група {group.Key} → {mergedName}";
                }
            }
        }

        private void ObjectListView1_ModelDropped(object? sender, ModelDropEventArgs e)
        {
            if (e.TargetModel is MergeFileItem targetItem && e.SourceModels != null)
            {
                foreach (var obj in e.SourceModels)
                {
                    if (obj is MergeFileItem sourceItem)
                    {
                        sourceItem.GroupId = targetItem.GroupId;
                    }
                }
                RefreshGroups();
            }
        }

        private void objectListView1_CanDrop(object sender, OlvDropEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void objectListView1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void toolStripButton_Play_Click(object sender, EventArgs e)
        {
            var items = GetItems();
            ConvertFiles = items.Select(x => x.File).ToArray();
            ConvertFileGroups = items
                .GroupBy(x => x.GroupId)
                .OrderBy(g => g.Key)
                .Select(g => (IEnumerable<IFileSystemInfoExt>)g.Select(x => x.File).ToArray())
                .ToArray();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void objectListView1_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                if (e.Data.GetData(DataFormats.FileDrop) is string[] filePaths)
                {
                    AddFilePaths(filePaths);
                }
            }
        }

        private void toolStripButton_AddFiles_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                AddFilePaths(openFileDialog1.FileNames);
            }
        }

        private void видалитиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteFiles();
        }
        /// <summary>
        /// видалити файли зі списку
        /// </summary>
        private void DeleteFiles()
        {
            if (objectListView1.SelectedObjects != null && objectListView1.SelectedObjects.Count > 0)
            {
                objectListView1.RemoveObjects(objectListView1.SelectedObjects);
                RefreshGroups();
            }
        }

        private void toolStripButton_Del_Click(object sender, EventArgs e)
        {
            DeleteFiles();
        }

        private void toolStripButton_NewGroup_Click(object? sender, EventArgs e)
        {
            if (objectListView1.SelectedObjects == null || objectListView1.SelectedObjects.Count == 0)
            {
                return;
            }

            var selected = objectListView1.SelectedObjects.Cast<MergeFileItem>().ToList();
            int nextGroupId = GetItems().Select(x => x.GroupId).DefaultIfEmpty(0).Max() + 1;

            foreach (var item in selected)
            {
                item.GroupId = nextGroupId;
            }

            RefreshGroups();
        }

        private void toolStripButton_Ungroup_Click(object? sender, EventArgs e)
        {
            var items = GetItems();
            if (items.Count == 0) return;

            var selected = objectListView1.SelectedObjects?.Cast<MergeFileItem>().ToList();
            if (selected != null && selected.Count > 0 && selected.Any(x => x.GroupId != 1))
            {
                foreach (var item in selected)
                {
                    item.GroupId = 1;
                }
            }
            else
            {
                foreach (var item in items)
                {
                    item.GroupId = 1;
                }
            }

            RefreshGroups();
        }

        private void contextMenuStrip1_Opening(object? sender, CancelEventArgs e)
        {
            bool hasSelection = objectListView1.SelectedObjects != null && objectListView1.SelectedObjects.Count > 0;
            bool hasItems = GetItems().Count > 0;

            новаГрупаToolStripMenuItem.Enabled = hasSelection;
            переміститиВГрупуToolStripMenuItem.Enabled = hasSelection;
            розгрупуватиToolStripMenuItem.Enabled = hasItems;
            видалитиToolStripMenuItem.Enabled = hasSelection;

            переміститиВГрупуToolStripMenuItem.DropDownItems.Clear();
            if (hasSelection)
            {
                var groupIds = GetItems().Select(x => x.GroupId).Distinct().OrderBy(x => x).ToList();
                foreach (int groupId in groupIds)
                {
                    var menuItem = new ToolStripMenuItem($"Група {groupId}")
                    {
                        Tag = groupId
                    };
                    menuItem.Click += MoveToGroupMenuItem_Click;
                    переміститиВГрупуToolStripMenuItem.DropDownItems.Add(menuItem);
                }
            }
        }

        private void MoveToGroupMenuItem_Click(object? sender, EventArgs e)
        {
            if (sender is not ToolStripMenuItem menuItem || menuItem.Tag is not int targetGroupId)
            {
                return;
            }

            if (objectListView1.SelectedObjects == null || objectListView1.SelectedObjects.Count == 0)
            {
                return;
            }

            foreach (var item in objectListView1.SelectedObjects.Cast<MergeFileItem>())
            {
                item.GroupId = targetGroupId;
            }

            RefreshGroups();
        }
    }
}
