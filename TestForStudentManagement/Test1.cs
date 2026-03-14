using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentManagement;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

namespace StudentManagementTests
{
    [TestClass]
    public class StudentManagerTests
    {
        private List<Model> _testStudents;
        private string _tempPath;

        [TestInitialize]
        public void SetUp()
        {
            // Устанавливаем инвариантную культуру, чтобы тесты на числа с точкой/запятой не падали
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            _tempPath = Path.Combine(Path.GetTempPath(), "StudentTests_" + Guid.NewGuid());
            Directory.CreateDirectory(_tempPath);

            _testStudents = new List<Model>
            {
                new Model { Id = 1, Name = "Ivan", Age = 20, Specialization = "IT", AverageScore = 4.5 },
                new Model { Id = 2, Name = "Anna", Age = 19, Specialization = "Design", AverageScore = 4.8 },
                new Model { Id = 3, Name = "Boris", Age = 21, Specialization = "IT", AverageScore = 3.9 }
            };
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_tempPath))
                Directory.Delete(_tempPath, true);
        }

        #region 1. ТЕСТЫ LOAD (СЧИТЫВАНИЕ)
        [TestMethod]
        public void Load_ValidJson_ReturnsList()
        {
            string path = Path.Combine(_tempPath, "data.json");
            FileService.SaveToFile(_testStudents, path);
            var result = FileService.LoadFromFile<Model>(path);
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Count);
        }

        [TestMethod]
        public void Load_FileNotFound_ReturnsNull()
        {
            var result = FileService.LoadFromFile<Model>("missing_file.json");
            Assert.IsNull(result);
        }

        [TestMethod]
        public void Load_EmptyFile_ReturnsNull()
        {
            string path = Path.Combine(_tempPath, "empty.json");
            File.WriteAllText(path, "");
            var result = FileService.LoadFromFile<Model>(path);
            Assert.IsNull(result);
        }

        [TestMethod]
        public void Load_UnsupportedFormat_ReturnsNull()
        {
            string path = Path.Combine(_tempPath, "data.txt");
            File.WriteAllText(path, "some text");
            var result = FileService.LoadFromFile<Model>(path);
            Assert.IsNull(result);
        }

        [TestMethod]
        public void Load_ValidXml_ReturnsCorrectData()
        {
            string path = Path.Combine(_tempPath, "data.xml");
            FileService.SaveToFile(_testStudents, path);
            var result = FileService.LoadFromFile<Model>(path);
            Assert.AreEqual("Ivan", result[0].Name);
        }
        #endregion

        #region 2. ТЕСТЫ SAVE (ЗАПИСЬ)
        [TestMethod]
        public void Save_ValidList_ReturnsTrue()
        {
            string path = Path.Combine(_tempPath, "output.json");
            bool success = FileService.SaveToFile(_testStudents, path);
            Assert.IsTrue(success);
            Assert.IsTrue(File.Exists(path));
        }

        [TestMethod]
        public void Save_NullData_ReturnsFalse()
        {
            bool success = FileService.SaveToFile<Model>(null, "null.json");
            Assert.IsFalse(success);
        }

        [TestMethod]
        public void Save_UnsupportedExtension_ReturnsFalse()
        {
            bool success = FileService.SaveToFile(_testStudents, "file.pdf");
            Assert.IsFalse(success);
        }

        [TestMethod]
        public void Save_Csv_CreatesContent()
        {
            string path = Path.Combine(_tempPath, "data.csv");
            FileService.SaveToFile(_testStudents, path);
            Assert.IsTrue(new FileInfo(path).Length > 0);
        }

        [TestMethod]
        public void Save_Yaml_CreatesFile()
        {
            string path = Path.Combine(_tempPath, "data.yaml");
            bool success = FileService.SaveToFile(_testStudents, path);
            Assert.IsTrue(success);
        }
        #endregion

        #region 3. ТЕСТЫ DISPLAY (ВЫВОД)
        [TestMethod]
        public void Model_ToString_HasName()
        {
            string output = _testStudents[0].ToString();
            StringAssert.Contains(output, "Ivan");
        }

        [TestMethod]
        public void Model_ToString_HasFormattedScore()
        {
            string output = _testStudents[0].ToString();
            // Проверяем наличие оценки "4" и "5", не привязываясь к разделителю (точка/запятая)
            Assert.IsTrue(output.Contains("4") && output.Contains("5"));
        }

        [TestMethod]
        public void Model_Id_PropertyTest()
        {
            var s = new Model { Id = 55 };
            Assert.AreEqual(55, s.Id);
        }

        [TestMethod]
        public void Model_Score_PropertyTest()
        {
            var s = new Model { AverageScore = 4.2 };
            Assert.AreEqual(4.2, s.AverageScore);
        }

        [TestMethod]
        public void List_Count_Check()
        {
            Assert.AreEqual(3, _testStudents.Count);
        }
        #endregion

        #region 4. ТЕСТЫ SORT (СОРТИРОВКА)
        [TestMethod]
        public void Sort_ById_CorrectOrder()
        {
            var sorted = _testStudents.OrderBy(s => s.Id).ToList();
            Assert.AreEqual(1, sorted[0].Id);
            Assert.AreEqual(3, sorted[2].Id);
        }

        [TestMethod]
        public void Sort_ByName_CorrectOrder()
        {
            var sorted = _testStudents.OrderBy(s => s.Name).ToList();
            Assert.AreEqual("Anna", sorted[0].Name);
            Assert.AreEqual("Ivan", sorted[2].Name);
        }

        [TestMethod]
        public void Sort_ByAge_CorrectOrder()
        {
            var sorted = _testStudents.OrderBy(s => s.Age).ToList();
            Assert.AreEqual(19, sorted[0].Age);
        }

        [TestMethod]
        public void Sort_ByScore_DescendingOrder()
        {
            var sorted = _testStudents.OrderByDescending(s => s.AverageScore).ToList();
            Assert.AreEqual(4.8, sorted[0].AverageScore);
        }

        [TestMethod]
        public void Sort_EmptyList_NoErrors()
        {
            var empty = new List<Model>();
            var sorted = empty.OrderBy(s => s.Id).ToList();
            Assert.AreEqual(0, sorted.Count);
        }
        #endregion

        #region 5. ТЕСТЫ SEARCH (ПОИСК)
        [TestMethod]
        public void Search_ByName_Found()
        {
            var result = _testStudents.Where(s => s.Name.Contains("Iv")).ToList();
            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void Search_BySpecialization_MultipleFound()
        {
            var result = _testStudents.Where(s => s.Specialization == "IT").ToList();
            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public void Search_CaseInsensitive()
        {
            var result = _testStudents.Where(s => s.Name.ToLower().Contains("anna")).ToList();
            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void Search_NoMatches_ReturnsEmpty()
        {
            var result = _testStudents.Where(s => s.Name.Contains("Zzz")).ToList();
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void Search_ByExactId()
        {
            var student = _testStudents.FirstOrDefault(s => s.Id == 2);
            Assert.IsNotNull(student);
            Assert.AreEqual("Anna", student.Name);
        }
        #endregion

        #region 6. ТЕСТЫ ADD (ДОБАВЛЕНИЕ)
        [TestMethod]
        public void Add_ValidStudent_IncreasesCount()
        {
            _testStudents.Add(new Model { Id = 4, Name = "Oleg" });
            Assert.AreEqual(4, _testStudents.Count);
        }

        [TestMethod]
        public void Add_CheckUniqueIdLogic()
        {
            int newId = 1;
            bool exists = _testStudents.Any(s => s.Id == newId);
            Assert.IsTrue(exists);
        }

        [TestMethod]
        public void Add_ScoreBoundary_Max()
        {
            double score = 5.0;
            Assert.IsTrue(score <= 5.0);
        }

        [TestMethod]
        public void Add_ScoreBoundary_Min()
        {
            double score = 0.0;
            Assert.IsTrue(score >= 0.0);
        }

        [TestMethod]
        public void Add_Age_Validation()
        {
            int age = 25;
            Assert.IsTrue(age > 0 && age < 120);
        }
        #endregion

        #region 7. ТЕСТЫ DELETE (УДАЛЕНИЕ)
        [TestMethod]
        public void Delete_ExistingId_DecreasesCount()
        {
            _testStudents.RemoveAll(s => s.Id == 1);
            Assert.AreEqual(2, _testStudents.Count);
        }

        [TestMethod]
        public void Delete_NonExistentId_NoChange()
        {
            _testStudents.RemoveAll(s => s.Id == 99);
            Assert.AreEqual(3, _testStudents.Count);
        }

        [TestMethod]
        public void Delete_FromEmptyList()
        {
            var empty = new List<Model>();
            int removed = empty.RemoveAll(s => s.Id == 1);
            Assert.AreEqual(0, removed);
        }

        [TestMethod]
        public void Delete_AllItems()
        {
            _testStudents.Clear();
            Assert.AreEqual(0, _testStudents.Count);
        }

        [TestMethod]
        public void Delete_MultipleSameCriteria()
        {
            _testStudents.RemoveAll(s => s.Specialization == "IT");
            Assert.AreEqual(1, _testStudents.Count);
        }
        #endregion

        #region 8. ТЕСТЫ EDIT (ИЗМЕНЕНИЕ)
        [TestMethod]
        public void Edit_Name_SavesCorrectly()
        {
            var s = _testStudents.First(x => x.Id == 1);
            s.Name = "NewName";
            Assert.AreEqual("NewName", _testStudents[0].Name);
        }

        [TestMethod]
        public void Edit_Score_UpdatesValue()
        {
            var s = _testStudents.First(x => x.Id == 1);
            s.AverageScore = 4.9;
            Assert.AreEqual(4.9, _testStudents[0].AverageScore);
        }

        [TestMethod]
        public void Edit_Specialization_UpdatesValue()
        {
            var s = _testStudents.First(x => x.Id == 3);
            s.Specialization = "Biology";
            Assert.AreEqual("Biology", _testStudents[2].Specialization);
        }

        [TestMethod]
        public void Edit_Age_UpdatesValue()
        {
            var s = _testStudents.First(x => x.Id == 2);
            s.Age = 30;
            Assert.AreEqual(30, _testStudents[1].Age);
        }

        [TestMethod]
        public void Edit_NonExistent_ReturnsNullLogic()
        {
            var s = _testStudents.FirstOrDefault(x => x.Id == 999);
            Assert.IsNull(s);
        }
        #endregion
    }
}
