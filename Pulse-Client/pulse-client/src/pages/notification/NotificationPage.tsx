import { useEffect, useState } from "react";
import MainLayout from "../../layouts/MainLayout";
import {
    getNotifications,
    markNotificationRead,
    markAllNotificationsRead
} from "../../api/notificationApi";
import { Notification } from "../../types/Notification";
import NotificationItem from "../../components/notification/NotificationItem";

export default function NotificationsPage() {

    const [notifications, setNotifications] = useState<Notification[]>([]);

    useEffect(() => {

        load();

    }, []);

    async function load() {

        const data = await getNotifications();

        setNotifications(data);

    }

    async function read(notification: Notification) {

        if (!notification.isRead) {

            await markNotificationRead(notification.id);

            load();

        }

    }

    async function readAll() {

        await markAllNotificationsRead();

        load();

    }

    return (

        <MainLayout>

            <div className="max-w-2xl mx-auto bg-white rounded-xl shadow">

                <div className="flex justify-between items-center p-5 border-b">

                    <h1 className="text-2xl font-bold">

                        Notifications

                    </h1>

                    <button
                        onClick={readAll}
                        className="text-blue-600"
                    >

                        Mark all as read

                    </button>

                </div>

                {

                    notifications.length === 0 && (

                        <div className="p-10 text-center text-gray-500">

                            No notifications

                        </div>

                    )

                }

                {

                    notifications.map(notification => (

                        <NotificationItem
                            key={notification.id}
                            notification={notification}
                            onRead={() => read(notification)}
                        />

                    ))

                }

            </div>

        </MainLayout>

    );

}