import { useEffect, useState } from "react";
import { StoryFeed } from "../../types/StoryFeed";
import { getStoryFeed } from "../../api/storyApi";
import StoryCard from "./StoryCard";
import StoryViewer from "./StoryViewer";
import CreateStory from "./CreateStory";

export default function StoryBar() {

    const [stories, setStories] = useState<StoryFeed[]>([]);
    const [selectedUserId, setSelectedUserId] = useState<string | null>(null);

    useEffect(() => {
        loadStories();
    }, []);

    async function loadStories() {

        try {

            const data = await getStoryFeed();

            setStories(data);

        }
        catch (err) {

            console.log(err);

        }

    }

    return (

        <div className="bg-white rounded-xl shadow p-4 mb-6">

            <div className="flex gap-5 overflow-x-auto">

                <CreateStory
                    onCreated={loadStories}
                />

                {stories.map(story => (

                    <StoryCard
                        key={story.userId}
                        story={story}
                        onClick={() =>
                            setSelectedUserId(story.userId)
                        }
                    />

                ))}

            </div>

            {selectedUserId && (

                <StoryViewer
                    userId={selectedUserId}
                    onClose={() => setSelectedUserId(null)}
                    onViewed={loadStories}
                />

            )}

        </div>

    );

}