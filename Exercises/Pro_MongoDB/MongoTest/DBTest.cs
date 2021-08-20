using System;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Threading;
using System.Collections.Generic;
using ETModel;

namespace App
{
    class Program
    {
        static void Main(string[] args)
        {
            //===>直接创建数据库连接
            // var client = new MongoClient("mongodb://127.0.0.1:27017/");
            // var database = client.GetDatabase("MMOGame01");
            // var collection = database.GetCollection<BsonDocument>("inventory");

            //===>使用DBConnect单例连接数据库,直接插入BsonDocument数据
            // var collection = Con.db.GetCollection<BsonDocument>("Inventory");
            // InsertTestDoc(collection);
            // var filter = Builders<BsonDocument>.Filter.Eq("status", "D");
            // var result = collection.Find(filter).ToList();
            // foreach (var doc in result) {
            //     Console.WriteLine(doc.ToJson());
            // }

            //===>创建Inventory数据对象(非BsonDocument)，使用异步保存到数据库
            var collection = Con.db.GetCollection<Inventory>("Inventory");
            SaveTestDateAsync<Inventory>(collection).Coroutine();

            // 进程长驻
            while (true)
            {
                try
                {
                    Thread.Sleep(1);
                    // ...
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }

        private static async ETVoid SaveTestDateAsync<T>(IMongoCollection<Inventory> collection)
		{
            if(collection.EstimatedDocumentCount()==0){
                Inventory[] data = InitTestData();
                foreach(Inventory inventory in data){
                    await Con.db.Save<Inventory>(inventory);
                }
            }
			
            List<Inventory> result = collection.Find(d => d.status == "D").ToList();
            foreach (Inventory doc in result) {
                Console.WriteLine(doc.ToJson());
            }
		}

        private static Inventory[] InitTestData(){
            List<Inventory> data = new List<Inventory>();
            Inventory i0 = EntityFactory.Create<Inventory>();
            i0.item = "journal";
            i0.qty = 25;
            i0.status = "A";
            i0.size = new Size{height=14.0,width=21.0,uom="cm"};
            Inventory i1 = EntityFactory.Create<Inventory>();
            i1.item = "notebook";
            i1.qty = 50;
            i1.status = "A";
            i1.size = new Size{height=8.5,width=11.0,uom="in"};
            Inventory i2 = EntityFactory.Create<Inventory>();
            i2.item = "paper";
            i2.qty = 100;
            i2.status = "D";
            i2.size = new Size{height=8.0,width=11.0,uom="in"};
            Inventory i3 = EntityFactory.Create<Inventory>();
            i3.item = "planner";
            i3.qty = 75;
            i3.status = "D";
            i3.size = new Size{height=22.85,width=30.0,uom="cm"};
            Inventory i4 = EntityFactory.Create<Inventory>();
            i4.item = "postcard";
            i4.qty = 45;
            i4.status = "A";
            i4.size = new Size{height=10.0,width=15.25,uom="cm"};
            data.Add(i0);
            data.Add(i1);
            data.Add(i2);
            data.Add(i3);
            data.Add(i4);
            return data.ToArray();
        }

        private static void InsertTestDoc(IMongoCollection<BsonDocument> collection){
            var documents = new[]
            {
                new BsonDocument
                {
                    { "item", "journal" },
                    { "qty", 25 },
                    { "size", new BsonDocument { { "h", 14.0 }, { "w", 21.0 }, { "uom", "cm" } } },
                    { "status", "A" }
                },
                new BsonDocument
                {
                    { "item", "notebook" },
                    { "qty", 50 },
                    { "size", new BsonDocument { { "h", 8.5 }, { "w", 11.0 }, { "uom", "in" } } },
                    { "status", "A" }
                },
                new BsonDocument
                {
                    { "item", "paper" },
                    { "qty", 100 },
                    { "size", new BsonDocument { { "h", 8.5 }, { "w", 11.0 }, { "uom", "in" } } },
                    { "status", "D" }
                },
                new BsonDocument
                {
                    { "item", "planner" },
                    { "qty", 75 },
                    { "size", new BsonDocument { { "h", 22.85 }, { "w", 30.0 }, { "uom", "cm" } } },
                    { "status", "D" }
                },
                new BsonDocument
                {
                    { "item", "postcard" },
                    { "qty", 45 },
                    { "size", new BsonDocument { { "h", 10.0 }, { "w", 15.25 }, { "uom", "cm" } } },
                    { "status", "A" } },
            };

            if(collection.EstimatedDocumentCount()==0)
                collection.InsertMany(documents);
        }
    }
}