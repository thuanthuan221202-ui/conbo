// node Tools/PixelVFX/export.cjs /path/to/pixel-vfx-codex
// https://github.com/888wing/pixel-vfx-codex at 7636ee640563ecdb018e3afb6e8a92f260e4f4bc
// Requires ImageMagick. RGBA PNG bytes avoid Unity import compression on iOS.
const fs = require('fs'), path = require('path'), {execFileSync} = require('child_process');
const src = path.resolve(process.argv[2]), dest = path.join(__dirname, '../../Assets/Resources/BossRoom');
require(src + '/engine/pxfx.js');
require(src + '/engine/kit.js');
fs.copyFileSync(src + '/LICENSE', path.join(dest, 'PixelVFX-LICENSE.txt'));
for (const id of ['sword-rain','phantom-cavalry','thunder-strike']) {
  require(src + '/fx/' + id + '.js');
  const d = PXFX.get(id), timing = PXFX.timing(d, {}), v = new PXFX.View(null,240,150);
  v.night = v.transparent = v.noProps = true;
  // Keep the original layout for particles and impacts, skip painting the sample opponents.
  v.api.pawn = v.api.pawnSprite = () => null;
  // Preserve the repo's sky on its own layer behind live units.
  const sky = id !== 'thunder-strike' && new PXFX.View(null,240,150);
  if (sky) {
    sky.night = sky.transparent = sky.noProps = true;
    sky.api.pawn = sky.api.pawnSprite = () => null;
    const domain = sky.api.domain.bind(sky.api);
    sky.api.domain = o => domain({...o,keepTransparent:false});
  }
  const count = Math.ceil(timing.length * 20), cols = 8, rows = Math.ceil(count/cols);
  const sheet = Buffer.alloc(cols*rows*240*150*4), header = Buffer.alloc(4+4*count);
  header.writeInt32LE(count);
  const background = sky && Buffer.alloc(sheet.length);
  for (let i=0; i<count; i++) {
    const frame = v.renderAt(d,i/20,timing,{noShake:true});
    if (v.errors) throw Error(id);
    header.writeFloatLE(frame.t,4+i*4);
    const buf = Buffer.from(v.pix.buffer);
    if (sky) {
      sky.renderAt(d,i/20,timing,{noShake:true});
      for (let j=0; j<36000; j++) {
        const x=j%240, y=Math.floor(j/240);
        if (buf[j*4+3] || !(sky.pix[j]>>>24)) continue;
        const fade=Math.min(1,x/40,(239-x)/40,y/20,Math.max(0,(111-y)/25));
        const offset=((Math.floor(i/cols)*150+y)*cols*240+(i%cols)*240+x)*4;
        background.writeUInt32LE(sky.pix[j],offset);
        background[offset+3]=Math.round(220*fade);
      }
    }
    for (let y=0; y<150; y++) {
      const offset = (Math.floor(i/cols)*150+y)*cols+i%cols;
      buf.copy(sheet,offset*960,y*960,(y+1)*960);
    }
  }
  if (sky) {
    const backdrop = execFileSync('convert',['-size',cols*240+'x'+rows*150,'-depth','8','rgba:-','-strip','png32:-'],{input:background,maxBuffer:16000000});
    fs.writeFileSync(path.join(dest,id+'-sky.bytes'),Buffer.concat([header,backdrop]));
  }
  const png = execFileSync('convert',['-size',cols*240+'x'+rows*150,'-depth','8','rgba:-','-strip','png32:-'],{input:sheet,maxBuffer:16000000});
  fs.writeFileSync(path.join(dest,id+'.bytes'),Buffer.concat([header,png]));
}
