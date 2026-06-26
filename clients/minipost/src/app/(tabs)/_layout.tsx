import { Tabs } from "expo-router";
import { ToggleThemeButton } from "@/components/ToggleThemeButton";
import { HomeIcon } from "lucide-react-native";

export default function TabsLayout() {
  return (
    <Tabs>
      <Tabs.Screen
        name={"index"}
        options={{
          title: "Home",
          tabBarIcon: ({ focused, color, size }) => (
            <HomeIcon color={color} size={size} />
          ),
          headerRight: () => {
            return <ToggleThemeButton />;
          },
        }}
      />
    </Tabs>
  );
}
