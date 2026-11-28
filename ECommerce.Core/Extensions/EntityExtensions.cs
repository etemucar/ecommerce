using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using ECommerce.Core.Base;

namespace ECommerce.Core.Extensions
{
    public static class EntityExtensions
    {
        public static TEntity SetAudit<TEntity>(this TEntity entity, IHttpContextAccessor httpContextAccessor)
            where TEntity : ModelBase
        {
            // var uid = httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(c =>
            //     c.Type == ClaimTypes.Sid);
            // if (uid == null)
            //     throw new Exception("Session does not contains user information");

            // if (!int.TryParse(uid.Value, out var userId))
            //     throw new Exception("User Id is not correct format.");

            if (entity.CreateDate.HasValue)
                entity.UpdateDate = DateTime.UtcNow ;
            else
                entity.CreateDate = DateTime.UtcNow;


            if (entity.CreatedBy.HasValue && entity.CreatedBy > 0)
                entity.UpdatedBy = entity.Id;
            else
                entity.CreatedBy = entity.Id;

            SetAuditRecursively(entity, entity.Id);

            return entity;
        }

        private static void SetAuditRecursively(object entity, int userId)
        {
            var props = entity.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .Where(x => x.CanWrite).ToList();

            var auditProps = props.Where(x =>
                new[] { "CreateDate", "CreatedBy", "UpdateDate", "UpdatedBy" }.Contains(x.Name)).ToList();
            auditProps.AddRange(props
                .Where(x => x.CanWrite && x.PropertyType.IsAbstract && x.PropertyType.IsGenericType).ToList());


            foreach (var property in auditProps)
            {
                if (property.CanWrite && property.PropertyType.IsAbstract && property.PropertyType.IsGenericType)
                    if (property.PropertyType.GetGenericTypeDefinition() == typeof(ICollection<>))
                        if (property.GetValue(entity) is ICollection items)
                            foreach (var col in items)
                                SetAuditRecursively(col, userId);


                switch (property.Name)
                {
                    case "CreateDate":
                        {
                            var val = property.GetValue(entity);
                            if (val == null)
                            {
                                property.SetValue(entity, DateTime.UtcNow);
                            }
                            else
                            {
                                var updDtProp = auditProps.FirstOrDefault(x => x.Name == "UpdateDate");
                                if (updDtProp != null) updDtProp.SetValue(entity, DateTime.UtcNow);
                            }

                            break;
                        }
                    case "CreatedBy":
                        {
                            var val = property.GetValue(entity);
                            if (val == null)
                            {
                                property.SetValue(entity, userId);
                            }
                            else
                            {
                                var updbyProp = auditProps.FirstOrDefault(x => x.Name == "UpdatedBy");
                                if (updbyProp != null) updbyProp.SetValue(entity, userId);
                            }

                            break;
                        }
                }
            }
        }
    }
}
