using System;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Threading;
namespace App
{
    class Program
    {
        static void Main(string[] args)
        {
            var client = new MongoClient("mongodb://127.0.0.1:27017/");
            var database = client.GetDatabase("MMOGame01");
            var collection = database.GetCollection<BsonDocument>("Inventory");
            Console.WriteLine(collection.EstimatedDocumentCount().ToString());

            // 插入练习数据
            InitTestDate(collection);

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

        private static void InitTestDate(IMongoCollection<BsonDocument> collection){
            var documents = new[]
            {
                new BsonDocument
                {
                    { "item", "journal" },
                    { "qty", 25 },
                    { "size", new BsonDocument { { "h", 14 }, { "w", 21 }, { "uom", "cm" } } },
                    { "status", "A" }
                },
                new BsonDocument
                {
                    { "item", "notebook" },
                    { "qty", 50 },
                    { "size", new BsonDocument { { "h", 8.5 }, { "w", 11 }, { "uom", "in" } } },
                    { "status", "A" }
                },
                new BsonDocument
                {
                    { "item", "paper" },
                    { "qty", 100 },
                    { "size", new BsonDocument { { "h", 8.5 }, { "w", 11 }, { "uom", "in" } } },
                    { "status", "D" }
                },
                new BsonDocument
                {
                    { "item", "planner" },
                    { "qty", 75 },
                    { "size", new BsonDocument { { "h", 22.85 }, { "w", 30 }, { "uom", "cm" } } },
                    { "status", "D" }
                },
                new BsonDocument
                {
                    { "item", "postcard" },
                    { "qty", 45 },
                    { "size", new BsonDocument { { "h", 10 }, { "w", 15.25 }, { "uom", "cm" } } },
                    { "status", "A" } },
            };

            if(collection.EstimatedDocumentCount()==0)
                collection.InsertMany(documents);
        }
    }
}