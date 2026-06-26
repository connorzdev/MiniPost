import { Text, Pressable } from "react-native";
import { SafeAreaView } from "react-native-safe-area-context";
import { Theme, useTheme } from "@/providers/ThemeProvider";

export default function HomeScreen() {
  const { theme, toggleTheme } = useTheme();

  return (
    <SafeAreaView
      className={`flex-1 bg-background justify-center items-center w-full h-full`}
    >
      <Pressable onPress={toggleTheme} className="mt-4">
        <Text
          className={"text-foreground"}
          style={{ fontSize: 16, fontWeight: "bold" }}
        >
          {theme === Theme.dark ? "Dark" : "Light"}
        </Text>
      </Pressable>
    </SafeAreaView>
  );
}
