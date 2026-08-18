import { Story } from "./Story";

export interface StoryFeed {
    userId: string;
    username: string;
    profileImageUrl?: string;
    hasUnViewedStory: boolean;
    latestStory: Story;
}