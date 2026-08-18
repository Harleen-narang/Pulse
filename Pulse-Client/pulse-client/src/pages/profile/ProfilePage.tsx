import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import MainLayout from "../../layouts/MainLayout";
import { UserProfile } from "../../types/UserProfile";
import { Post } from "../../types/post";
import { getFollowers,getFollowing } from "../../api/profileApi";
import FollowersModal from "../../components/profile/FollowersModal";
import FollowingModal from "../../components/profile/FollowersModal";
import { useAuth } from "../../context/AuthContext";
import { FaEllipsisV } from "react-icons/fa";
import { deletePost } from "../../api/postApi";

import {
    getProfile,
    getUserPosts,
    isFollowing,
    followUser,
    unfollowUser
} from "../../api/profileApi";

export default function ProfilePage() {

    const { userId } = useParams();

console.log(userId);
    const [profile, setProfile] = useState<UserProfile | null>(null);
    const [posts, setPosts] = useState<Post[]>([]);
    const [following, setFollowing] = useState(false);
    const [loading, setLoading] = useState(true);
const [followersOpen, setFollowersOpen] = useState(false);
const [followers, setFollowers] = useState([]);
const [followingOpen, setFollowingOpen] = useState(false);
const [followingUsers, setFollowingUsers] = useState([]);
const { user } = useAuth();
const [menuOpen, setMenuOpen] = useState<string | null>(null);
const isMyProfile = user?.userId === userId;
    useEffect(() => {

        if (userId)
            loadProfile();

    }, [userId]);
    async function openFollowing() {

    const data = await getFollowing(userId!);

    setFollowingUsers(data);

    setFollowingOpen(true);
}
async function handleDeletePost(postId: string) {

    if (!window.confirm("Delete this post?"))
        return;

    try {

        await deletePost(postId);

        setPosts(prev =>
            prev.filter(x => x.id !== postId)
        );

        if (profile) {
            setProfile({
                ...profile,
                postsCount: profile.postsCount - 1
            });
        }

        alert("Post deleted successfully");

    }
    catch (err) {

        console.log(err);

        alert("Failed to delete post");

    }

}
async function openFollowers() {

    const data = await getFollowers(userId!);

    setFollowers(data);

    setFollowersOpen(true);

}
    async function loadProfile() {

        try {

            setLoading(true);

            const profileData = await getProfile(userId!);
            const postData = await getUserPosts(userId!);
            const followData = await isFollowing(userId!);

            setProfile(profileData);
            setPosts(postData);
            setFollowing(followData);

        }
        catch (err) {

            console.log(err);

        }
        finally {

            setLoading(false);

        }

    }

    async function toggleFollow() {

        if (!profile)
            return;

        try {

            if (following) {

                await unfollowUser(profile.id);

                setFollowing(false);

                setProfile({
                    ...profile,
                    followersCount: profile.followersCount - 1
                });

            }
            else {

                await followUser(profile.id);

                setFollowing(true);

                setProfile({
                    ...profile,
                    followersCount: profile.followersCount + 1
                });

            }

        }
        catch (err) {

            console.log(err);

        }

    }

    if (loading)
        return (
            <MainLayout>
                <div className="text-center mt-10 text-xl">
                    Loading...
                </div>
            </MainLayout>
        );

    if (!profile)
        return (
            <MainLayout>
                <div className="text-center mt-10 text-red-600">
                    User not found.
                </div>
            </MainLayout>
        );

    return (

        <MainLayout>

            <div className="max-w-5xl mx-auto">

                {/* Cover */}

                <div className="h-64 bg-gray-300 rounded-xl overflow-hidden">

                    {profile.coverImageUrl && (

                        <img
                            src={profile.coverImageUrl}
                            className="w-full h-full object-cover"
                        />

                    )}

                </div>

                {/* Profile */}

                <div className="flex justify-between items-end -mt-16 px-8">

                    <div className="flex gap-5 items-end">

                        <img
                            src={
                                profile.profileImageUrl ||
                                "https://ui-avatars.com/api/?name=" +
                                profile.username
                            }
                            className="w-32 h-32 rounded-full border-4 border-white object-cover"
                        />

                        <div>

                            <h1 className="text-3xl font-bold">

                                {profile.firstName} {profile.lastName}

                                {profile.isVerified && " ✔"}

                            </h1>

                            <p className="text-gray-500">

                                @{profile.username}

                            </p>

                            <p className="mt-3">

                                {profile.bio}

                            </p>

                        </div>

                    </div>

                  {!isMyProfile && (
    <button
        onClick={toggleFollow}
        className={`px-6 py-2 rounded-lg text-white ${
            following
                ? "bg-gray-500"
                : "bg-blue-600"
        }`}
    >
        {following ? "Following" : "Follow"}
    </button>
)}

                </div>

                {/* Stats */}

                <div className="flex justify-center gap-20 mt-10 text-center">

                    <div>

                        <div className="font-bold text-2xl">

                            {profile.postsCount}

                        </div>

                        <div className="text-gray-500">

                            Posts

                        </div>

                    </div>

                   <div
    className="cursor-pointer"
    onClick={openFollowers}
>
    <div className="font-bold text-2xl">
        {profile.followersCount}
    </div>

    <div className="text-gray-500">
        Followers
    </div>
</div>

                    <div
    className="cursor-pointer"
    onClick={openFollowing}
>

                        <div className="font-bold text-2xl">

                            {profile.followingCount}

                        </div>

                        <div className="text-gray-500">

                            Following

                        </div>

                    </div>

                </div>

                {/* Posts */}

                <div className="grid grid-cols-3 gap-4 mt-12">
{posts.map(post => (

    <div
        key={post.id}
        className="relative aspect-square rounded-lg overflow-hidden shadow group"
    >

        <img
            src={post.imageUrl}
            className="w-full h-full object-cover"
        />

        {isMyProfile && (

            <div className="absolute top-2 right-2">

                <button
                    onClick={() =>
                        setMenuOpen(
                            menuOpen === post.id
                                ? null
                                : post.id
                        )
                    }
                    className="bg-black/50 text-white rounded-full p-2"
                >
                    <FaEllipsisV />
                </button>

                {menuOpen === post.id && (

                    <div className="absolute right-0 mt-2 bg-white rounded-lg shadow-lg w-32 z-50">

                        <button
                            onClick={() =>
                                handleDeletePost(post.id)
                            }
                            className="w-full text-left px-4 py-2 text-red-600 hover:bg-gray-100"
                        >
                            Delete
                        </button>

                    </div>

                )}

            </div>

        )}

    </div>

))}
                    {/* {posts.map(post => (

                        <div
                            key={post.id}
                            className="aspect-square overflow-hidden rounded-lg shadow cursor-pointer hover:opacity-90"
                        >

                            <img
                                src={post.imageUrl}
                                className="w-full h-full object-cover"
                            />

                        </div>

                    ))} */}

                </div>

                {posts.length === 0 && (

                    <div className="text-center text-gray-500 mt-16">

                        No posts yet.

                    </div>

                )}

            </div>
<FollowersModal
    open={followersOpen}
    users={followers}
    onClose={() => setFollowersOpen(false)}
/>
<FollowingModal
    open={followingOpen}
    users={followingUsers}
    onClose={() => setFollowingOpen(false)}
/>
        </MainLayout>

    );

}