using System;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Bson.Serialization;
using System.Threading;
using System.Collections.Generic;
using ETModel;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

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
            // SaveTestDoc(collection);


            //===>创建Inventory数据对象(非BsonDocument)，使用异步保存到数据库
            var collection = Con.db.GetCollection<Inventory>("Inventory");
            SaveTestDateAsync(collection).Coroutine();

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

        private static void SaveTestDoc(IMongoCollection<BsonDocument> collection){
            if(collection.EstimatedDocumentCount()==0){
                BsonDocument[] documents = InitTestDoc();
                collection.InsertMany(documents);
            }

            // 等于，小于，小于等于，大于，大于等于操作符过滤
            // var filter = Builders<BsonDocument>.Filter.Eq("status", "D");
            // var filter = Builders<BsonDocument>.Filter.Lt("size.h", 15);
            // var filter = Builders<BsonDocument>.Filter.Lte("size.h", 15);
            // var filter = Builders<BsonDocument>.Filter.Gt("size.h", 15);
            // var filter = Builders<BsonDocument>.Filter.Gte("size.h", 15);
            // 联合操作符过滤
            var builder = Builders<BsonDocument>.Filter;
            // var filter = builder.And(builder.Eq("status", "A"), builder.Lt("qty", 30));
            // var filter = builder.Or(builder.Eq("status", "A"), builder.Lt("qty", 30));
            var filter = builder.And(
                   builder.Eq("status", "A"),
                   builder.Or(builder.Lt("qty", 30), builder.Regex("item", new BsonRegularExpression("^p")))
            );
            
            var result = collection.Find(filter).ToList();
            foreach (BsonDocument doc in result) {
                Console.WriteLine(doc.ToJson());
            }
        }

        private static async ETVoid SaveTestDateAsync(IMongoCollection<Inventory> collection)
		{
            if(collection.EstimatedDocumentCount()==0){
                List<Inventory> data = InitTestData();
                await Con.db.Save<Inventory>(data);
            }

            // 反序列化练习
            var json = "{'_id' : NumberLong(106826107781198), 'status' : 'C','item' : 'Sixjournal', 'qty' : NumberInt(85), 'size' : {'h' : 14.0, 'w' : 21.0, 'uom' : 'cm'}}";
            Inventory inventory = BsonSerializer.Deserialize<Inventory>(json);
            // 序列化练习
            Console.WriteLine("BsonSerializer:"+inventory.ToJson());

            // 之前节用到的操作符过滤查询

            // Lambda表达式过滤查询
            // Expression<Func<Inventory, bool>> filter = (s => s.status == "A");
            // Expression<Func<Inventory, bool>> filter = (s => s.status == "A" && s.size.height <= 30);
            // Expression<Func<Inventory, bool>> filter = (s => s.status == "D" && ( Regex.IsMatch(s.item,"^p") || s.qty < 30));

			// json过滤查询
            var filter = new JsonFilterDefinition<Inventory>("{'status':{$eq:'A'}, 'qty':{$lt:30}}");

            List<Inventory> result = collection.Find(filter).ToList();
            foreach (Inventory doc in result) {
                Console.WriteLine(doc.ToJson());
            }
		}

        private static List<Inventory> InitTestData(){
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
            return data;
        }

        private static BsonDocument[] InitTestDoc(){
            BsonDocument[] documents = new[]
            {
                new BsonDocument
                {
                    { "_id" , (long)106789316853761},
                    { "item", "journal" },
                    { "qty", 25 },
                    { "size", new BsonDocument { { "h", 14.0 }, { "w", 21.0 }, { "uom", "cm" } } },
                    { "status", "A" }
                },
                new BsonDocument
                {
                    { "_id" , (long)106789316853762},
                    { "item", "notebook" },
                    { "qty", 50 },
                    { "size", new BsonDocument { { "h", 8.5 }, { "w", 11.0 }, { "uom", "in" } } },
                    { "status", "A" }
                },
                new BsonDocument
                {
                    { "_id" , (long)106789316853763},
                    { "item", "paper" },
                    { "qty", 100 },
                    { "size", new BsonDocument { { "h", 8.5 }, { "w", 11.0 }, { "uom", "in" } } },
                    { "status", "D" }
                },
                new BsonDocument
                {
                    { "_id" , (long)106789316853764},
                    { "item", "planner" },
                    { "qty", 75 },
                    { "size", new BsonDocument { { "h", 22.85 }, { "w", 30.0 }, { "uom", "cm" } } },
                    { "status", "D" }
                },
                new BsonDocument
                {
                    { "_id" , (long)106789316853765},
                    { "item", "postcard" },
                    { "qty", 45 },
                    { "size", new BsonDocument { { "h", 10.0 }, { "w", 15.25 }, { "uom", "cm" } } },
                    { "status", "A" } },
            };

            return documents;
        }
    }
}