using Answer.Pooling;
using NUnit.Framework;
using System.IO;
using UnityEngine;

namespace Answer.Tests
{
    public class PoolingTests
    {
        /// <summary>
        /// Test 1: Checks if ProjectilePool file exists in Assets/Answer folder
        /// </summary>
        [Test]
        public void ProjectilePoolFileExists()
        {
            string projectilePoolPath = Path.Combine("Assets", "Answer", "ProjectilePool.cs");
            Assert.IsTrue(File.Exists(projectilePoolPath), $"ProjectilePool.cs file should exist at {projectilePoolPath}");
        }

        /// <summary>
        /// Test 2: Checks if EnemyPool file exists in Assets/Answer folder
        /// </summary>
        [Test]
        public void EnemyPoolFileExists()
        {
            string enemyPoolPath = Path.Combine("Assets", "Answer", "EnemyPool.cs");
            Assert.IsTrue(File.Exists(enemyPoolPath), $"EnemyPool.cs file should exist at {enemyPoolPath}");
        }

        /// <summary>
        /// Test 3: Verifies that EnemyPool class exists and inherits from ObjectPoolManager
        /// </summary>
        [Test]
        public void EnemyPoolClassExists()
        {
            Assert.IsTrue(typeof(EnemyPool).IsSubclassOf(typeof(ObjectPooling.ObjectPoolManager)),
                "EnemyPool should exist and inherit from ObjectPoolManager");
        }

        /// <summary>
        /// Test 4: Verifies that ProjectilePool class exists and inherits from ObjectPoolManager
        /// </summary>
        [Test]
        public void ProjectilePoolClassExists()
        {
            Assert.IsTrue(typeof(ProjectilePool).IsSubclassOf(typeof(ObjectPooling.ObjectPoolManager)),
                "ProjectilePool should exist and inherit from ObjectPoolManager");
        }

        /// <summary>
        /// Test 5: Verifies that DummyScript has SpawnEnemy method
        /// </summary>
        [Test]
        public void DummyScriptHasSpawnEnemyMethod()
        {
            var method = typeof(DummyScript).GetMethod("SpawnEnemy");
            Assert.IsNotNull(method, "DummyScript should have SpawnEnemy() method");
            Assert.AreEqual(typeof(GameObject), method.ReturnType, "SpawnEnemy() should return GameObject");
        }

        /// <summary>
        /// Test 6: Verifies that DummyScript has SpawnProjectile method
        /// </summary>
        [Test]
        public void DummyScriptHasSpawnProjectileMethod()
        {
            var method = typeof(DummyScript).GetMethod("SpawnProjectile");
            Assert.IsNotNull(method, "DummyScript should have SpawnProjectile() method");
            Assert.AreEqual(typeof(GameObject), method.ReturnType, "SpawnProjectile() should return GameObject");
        }

        /// <summary>
        /// Test 7: Verifies DummyScript namespace and class visibility
        /// </summary>
        [Test]
        public void DummyScriptNamespaceAndVisibility()
        {
            var type = typeof(DummyScript);
            Assert.AreEqual("Answer.Pooling", type.Namespace, "DummyScript should be in Answer.Pooling namespace");
            Assert.IsTrue(type.IsPublic, "DummyScript should be public");
        }

        /// <summary>
        /// Test 8: Verifies that EnemyPool and ProjectilePool are in correct namespace
        /// </summary>
        [Test]
        public void PoolClassesInCorrectNamespace()
        {
            Assert.AreEqual("Answer.Pooling", typeof(EnemyPool).Namespace, "EnemyPool should be in Answer.Pooling namespace");
            Assert.AreEqual("Answer.Pooling", typeof(ProjectilePool).Namespace, "ProjectilePool should be in Answer.Pooling namespace");
        }
    }
}