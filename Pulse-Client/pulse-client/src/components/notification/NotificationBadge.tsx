import { useEffect, useState } from "react";
import { getUnreadNotificationCount } from "../../api/notificationApi";

export default function NotificationBadge() {

    const [count, setCount] = useState(0);

    useEffect(() => {

        load();

    }, []);

    async function load() {

        const data = await getUnreadNotificationCount();

        setCount(data);

    }

    if (count === 0)
        return null;

    return (

        <span
            className="absolute -top-1 -right-1
            bg-red-600 text-white rounded-full
            text-xs px-2"
        >

            {count}

        </span>

    );

}