import { useEffect, useState } from "react";

interface Props {
    duration?: number;
    onComplete: () => void;
}

export default function StoryProgress({
    duration = 5000,
    onComplete
}: Props) {

    const [progress, setProgress] = useState(0);

    useEffect(() => {

        setProgress(0);

        const interval = setInterval(() => {

            setProgress(prev => {

                const next = prev + 100 / (duration / 100);

                if (next >= 100) {

                    clearInterval(interval);

                    onComplete();

                    return 100;

                }

                return next;

            });

        }, 100);

        return () => clearInterval(interval);

    }, [duration, onComplete]);

    return (

        <div className="w-full h-1 bg-gray-600 rounded-full overflow-hidden">

            <div
                className="h-full bg-white transition-all"
                style={{
                    width: `${progress}%`
                }}
            />

        </div>

    );

}