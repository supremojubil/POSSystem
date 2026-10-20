using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSystem.Domain {
    public class Utilities {
        public static void SetComboSource<T>(ComboBox cmb, List<T> items, string displayMember, string valueMember) {
            cmb.DataSource = items;
            cmb.DisplayMember = displayMember;
            cmb.ValueMember = valueMember;
        }
        public static void SetLinkLabel(Control lnk, string description, int count) {
            if (count > 0) {
                lnk.Text = $"{description} ({count})";
                lnk.Enabled = true;
                lnk.ForeColor = Color.Red;
            }
            else {
                lnk.Text = description;
                //
                lnk.Enabled = false;
            }
        }

        public static void SetRadioSelection(RadioButton selected, Dictionary<RadioButton, Action> radioButtonMap) {
            if (!selected.Checked) return;
            // Reset all
            foreach (var action in radioButtonMap.Values) {
                action.Invoke(); // set the corresponding boolean to true
            }
            if (radioButtonMap.TryGetValue(selected, out var setSelectedAction)) {
                setSelectedAction.Invoke();
            }
        }

        public static DataTable CreateEmptyDataTable<T>() {
            var table = new DataTable();
            var properties = GetPropertyAccessors(typeof(T));

            foreach (var prop in properties) {
                table.Columns.Add(prop.Name, prop.Type);
            }

            return table;
        }

        public static DataTable GetDataSourceTableList<T>(IEnumerable<T> data) {
            var list = data?.ToList() ?? new List<T>();
            var table = CreateEmptyDataTable<T>();
            var properties = GetPropertyAccessors(typeof(T));

            foreach (var item in list) {
                var row = table.NewRow();
                foreach (var prop in properties) {
                    row[prop.Name] = prop.Getter(item) ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }

        public static DataTable GetDataSourceTable<T>(T item) {
            var table = CreateEmptyDataTable<T>();
            var properties = GetPropertyAccessors(typeof(T));

            if (item != null) {
                var row = table.NewRow();
                foreach (var prop in properties) {
                    row[prop.Name] = prop.Getter(item) ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }

        private static List<PropertyAccessor> GetPropertyAccessors(Type type) {
            return _propertyCache.GetOrAdd(type, t => {
                return t.GetProperties().Where(p => p.CanRead).Select(p => new PropertyAccessor {
                    Name = p.Name,
                    Type = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType,
                    Getter = (object obj) => p.GetValue(obj, null)
                }).ToList();
            });
        }

        private static readonly ConcurrentDictionary<Type, List<PropertyAccessor>> _propertyCache =
            new ConcurrentDictionary<Type, List<PropertyAccessor>>();

        private class PropertyAccessor {
            public string Name { get; set; }
            public Type Type { get; set; }
            public Func<object, object> Getter { get; set; }
        }
    }
}
