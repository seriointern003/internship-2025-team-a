import asyncio

async def run_telemetry():
    print("IoT Hub device sending periodic messages")
    while True:
        print("send periodic message")
        await asyncio.sleep(1)


def main():
    print ("IoT Hub device client is running")
    print ("Press Ctrl-C to exit")

    loop = asyncio.get_event_loop()
    try:
        # Run the sample in the event loop
        loop.run_until_complete(run_telemetry())
    except KeyboardInterrupt:
        print("IoTHubClient stopped by user")
    finally:
        # Upon application exit, shut down the client
        print("Shutting down IoTHubClient")
        loop.close()


if __name__ == '__main__':
    main()
