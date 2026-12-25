package com.silentradar.photos;

import android.app.Activity;
import android.content.ClipData;
import android.content.Intent;
import android.graphics.Bitmap;
import android.graphics.ImageDecoder;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.provider.MediaStore;
import android.util.Log;
import com.unity3d.player.UnityPlayer;
import java.io.File;
import java.io.FileOutputStream;
import java.util.ArrayList;
import java.util.List;
import java.util.UUID;

/** Shows the system photo picker and saves small new JPEG copies. A new JPEG holds no location or camera data. */
public class PhotoPickerActivity extends Activity {
    public static void open(Activity from, String folder, int most, String receiver) {
        Intent intent = new Intent(from, PhotoPickerActivity.class);
        intent.putExtra("folder", folder).putExtra("most", most).putExtra("receiver", receiver);
        from.startActivity(intent);
    }

    @Override protected void onCreate(Bundle state) {
        super.onCreate(state);
        if (state != null) return; // the picker is already open
        int most = getIntent().getIntExtra("most", 1);
        Intent pick;
        if (Build.VERSION.SDK_INT >= 33) {
            pick = new Intent(MediaStore.ACTION_PICK_IMAGES).setType("image/*");
            if (most > 1) pick.putExtra(MediaStore.EXTRA_PICK_IMAGES_MAX, most);
        } else {
            pick = new Intent(Intent.ACTION_GET_CONTENT).setType("image/*").addCategory(Intent.CATEGORY_OPENABLE);
            pick.putExtra(Intent.EXTRA_ALLOW_MULTIPLE, most > 1);
        }
        try { startActivityForResult(pick, 1); } catch (RuntimeException e) { answer(""); }
    }

    @Override protected void onActivityResult(int request, int result, Intent data) {
        super.onActivityResult(request, result, data);
        final List<Uri> chosen = new ArrayList<>();
        if (result == RESULT_OK && data != null) {
            ClipData clip = data.getClipData();
            if (clip != null) for (int i = 0; i < clip.getItemCount(); i++) chosen.add(clip.getItemAt(i).getUri());
            else if (data.getData() != null) chosen.add(data.getData());
        }
        final int most = getIntent().getIntExtra("most", 1);
        final File folder = new File(getIntent().getStringExtra("folder"));
        new Thread(() -> {
            StringBuilder names = new StringBuilder();
            for (int i = 0; i < chosen.size() && i < most; i++) {
                try { names.append(copy(chosen.get(i), folder)).append('\n'); }
                catch (Exception e) { Log.w("SilentRadar", "A photo could not be read: " + e.getClass().getSimpleName()); }
            }
            runOnUiThread(() -> answer(names.toString()));
        }).start();
    }

    private String copy(Uri from, File folder) throws Exception {
        String name = UUID.randomUUID().toString().replace("-", "");
        Bitmap large = ImageDecoder.decodeBitmap(ImageDecoder.createSource(getContentResolver(), from), (decoder, info, source) -> {
            float scale = Math.min(1f, 1280f / Math.max(info.getSize().getWidth(), info.getSize().getHeight()));
            decoder.setTargetSize(Math.max(1, Math.round(info.getSize().getWidth() * scale)), Math.max(1, Math.round(info.getSize().getHeight() * scale)));
            decoder.setAllocator(ImageDecoder.ALLOCATOR_SOFTWARE);
        });
        float small = Math.min(1f, 320f / Math.max(large.getWidth(), large.getHeight()));
        Bitmap thumb = Bitmap.createScaledBitmap(large, Math.max(1, Math.round(large.getWidth() * small)), Math.max(1, Math.round(large.getHeight() * small)), true);
        write(large, new File(folder, name + ".jpg"));
        write(thumb, new File(folder, name + "_s.jpg"));
        return name + ".jpg";
    }

    private static void write(Bitmap picture, File to) throws Exception {
        try (FileOutputStream out = new FileOutputStream(to)) { picture.compress(Bitmap.CompressFormat.JPEG, 86, out); }
    }

    private void answer(String names) {
        UnityPlayer.UnitySendMessage(getIntent().getStringExtra("receiver"), "OnPicked", names);
        finish();
    }
}
