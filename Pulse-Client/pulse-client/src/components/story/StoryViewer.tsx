import { useEffect, useState, useCallback } from "react";
import { X, ChevronLeft, ChevronRight } from "lucide-react";
import { Story } from "../../types/Story";
import { getUserStories, viewStory } from "../../api/storyApi";
import StoryProgress from "./StoryProgress";

interface Props {
    userId: string;
    onClose: () => void;
    onViewed: () => void;
}

export default function StoryViewer({
    userId,
    onClose,
    onViewed
}: Props) {

    const [stories, setStories] = useState<Story[]>([]);
    const [currentIndex, setCurrentIndex] = useState(0);
    const [loading, setLoading] = useState(true);

    const currentStory = stories[currentIndex];

    useEffect(() => {
        loadStories();
    }, [userId]);

    async function loadStories() {

        try {

            setLoading(true);

            const data = await getUserStories(userId);

            setStories(data);

            if (data.length > 0) {

                await viewStory(data[0].id);

                onViewed();

            }

        }
        catch (err) {

            console.log(err);

        }
        finally {

            setLoading(false);

        }

    }

    const nextStory = useCallback(async () => {

        if (currentIndex >= stories.length - 1) {

            onClose();

            return;

        }

        const next = currentIndex + 1;

        setCurrentIndex(next);

        await viewStory(stories[next].id);

        onViewed();

    }, [currentIndex, stories, onClose, onViewed]);

    const previousStory = () => {

        if (currentIndex === 0)
            return;

        setCurrentIndex(currentIndex - 1);

    };

    useEffect(() => {

        function handleKey(e: KeyboardEvent) {

            if (e.key === "ArrowRight") {

                nextStory();

            }

            if (e.key === "ArrowLeft") {

                previousStory();

            }

            if (e.key === "Escape") {

                onClose();

            }

        }

        window.addEventListener("keydown", handleKey);

        return () =>
            window.removeEventListener("keydown", handleKey);

    }, [nextStory]);

    if (loading) {

        return (

            <div className="fixed inset-0 bg-black/90 flex items-center justify-center text-white text-xl z-50">

                Loading...

            </div>

        );

    }

    if (!currentStory)
        return null;

    return (

        <div className="fixed inset-0 bg-black/95 flex items-center justify-center z-50">

            <button
                onClick={onClose}
                className="absolute top-5 right-5 text-white"
            >
                <X size={32} />
            </button>

            <div className="absolute top-5 left-5 right-5">

                <StoryProgress
                    key={currentStory.id}
                    duration={5000}
                    onComplete={nextStory}
                />

            </div>

            <button
                onClick={previousStory}
                className="absolute left-5 text-white"
            >
                <ChevronLeft size={45} />
            </button>

            <div className="max-w-md w-full">

                <div className="flex items-center gap-3 mb-4">

                    <img
                        src={
                            currentStory.profileImageUrl ||
                            `https://ui-avatars.com/api/?name=${currentStory.username}`
                        }
                        className="w-12 h-12 rounded-full object-cover border-2 border-white"
                    />

                    <div>

                        <div className="text-white font-semibold">

                            @{currentStory.username}

                        </div>

                        <div className="text-gray-300 text-sm">

                            {new Date(
                                currentStory.createdAt
                            ).toLocaleString()}

                        </div>

                    </div>

                </div>

                <img
                    src={currentStory.imageUrl}
                    className="rounded-xl w-full max-h-[75vh] object-contain"
                />

                {currentStory.caption && (

                    <div className="text-white mt-4 text-center">

                        {currentStory.caption}

                    </div>

                )}

                <div className="text-center text-gray-400 mt-3">

                    {currentIndex + 1} / {stories.length}

                </div>

            </div>

            <button
                onClick={nextStory}
                className="absolute right-5 text-white"
            >
                <ChevronRight size={45} />
            </button>

        </div>

    );

}