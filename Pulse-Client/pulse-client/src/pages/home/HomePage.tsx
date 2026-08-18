import { useEffect, useState } from "react";
import MainLayout from "../../layouts/MainLayout";
import { getFeed } from "../../api/postApi";
import { Post } from "../../types/post";
import PostCard from "../../components/post/PostCard";
import StoryBar from "../../components/story/StoryBar";
export default function HomePage() {

    const [posts, setPosts] = useState<Post[]>([]);

    useEffect(() => {

        loadPosts();

    }, []);

    async function loadPosts() {

        const data = await getFeed();

        setPosts(data);

    }

   return (

    <MainLayout>

        <div className="max-w-2xl mx-auto">

            <StoryBar />

            <div className="mt-6 space-y-6">

                {posts.map(post => (

                    <PostCard
                        key={post.id}
                        post={post}
                    />

                ))}

            </div>

        </div>

    </MainLayout>

);

}