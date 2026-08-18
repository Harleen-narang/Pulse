using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Infrastructure.Persistence.Configurations
{
    public class UserFollowConfiguration : IEntityTypeConfiguration<UserFollow>
    {
        public void Configure(EntityTypeBuilder<UserFollow> builder)
        {
            builder.ToTable("UserFollows");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Follower)
                   .WithMany(x => x.Following)
                   .HasForeignKey(x => x.FollowerId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Following)
                   .WithMany(x => x.Followers)
                   .HasForeignKey(x => x.FollowingId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new
            {
                x.FollowerId,
                x.FollowingId
            }).IsUnique();
        }
    }
}
