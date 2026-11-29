using System;
using Interfaces;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace JobSpace.Models
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public sealed class JobLink : IWithId
    {
        public object Id { get; set; } = ObjectId.GenerateNewId();
        public object ParentId { get; set; }
        public object ChildId { get; set; }
    }
}
