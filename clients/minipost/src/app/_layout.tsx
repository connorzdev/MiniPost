import "../../global.css";

import { Stack } from "expo-router";
import { View } from "react-native";
import { AnimatedSplashOverlay } from "@/components/animated-icon";
import { ThemeProvider } from "@/providers/ThemeProvider";

export default function TabLayout() {
  return (
    <ThemeProvider>
      <View className={"flex-1"}>
        <AnimatedSplashOverlay />
        <Stack>
          <Stack.Screen name={"(tabs)"} options={{ headerShown: false }} />
        </Stack>
      </View>
    </ThemeProvider>
  );
}
