import { StoryFeed } from "../../types/StoryFeed";

interface Props {
    story: StoryFeed;
    onClick: () => void;
}

export default function StoryCard({
    story,
    onClick
}: Props) {

    return (

        <div
            onClick={onClick}
            className="flex flex-col items-center cursor-pointer min-w-[80px]"
        >

            <div
                className={`p-[3px] rounded-full ${
                    story.hasUnViewedStory
                        ? "bg-gradient-to-tr from-pink-500 via-red-500 to-yellow-400"
                        : "bg-gray-300"
                }`}
            >

                <img
                    src={
                        story.profileImageUrl ||
                        "https://ui-avatars.com/api/?name=" +
                        story.username
                    }
                    className="w-16 h-16 rounded-full border-2 border-white object-cover"
                />

            </div>

            <div
                className="text-xs mt-2 text-center truncate w-16"
            >
                {story.username}
            </div>

        </div>

    );

}